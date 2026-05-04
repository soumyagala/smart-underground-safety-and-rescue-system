import subprocess
import threading
import asyncio
from fastapi import FastAPI, WebSocket, Request
from fastapi.responses import HTMLResponse
import uvicorn
import typing as t

# --- Configuration ---
HOST = "127.0.0.1"
PORT = 8001 # <--- PORT CHANGED TO 8001
CPP_EXECUTABLE = "./CDemo.out" 

app = FastAPI()

# A queue to safely pass events from the synchronous C++ monitoring thread
# to the asynchronous FastAPI event loop.
event_queue: asyncio.Queue = asyncio.Queue()

# A set to keep track of all active WebSocket connections for broadcasting
active_websockets: t.Set[WebSocket] = set()


# --- C++ Monitoring Thread (Synchronous) ---

def run_cpp_and_monitor():
    """
    Runs the C++ executable in a separate thread and monitors its stdout.
    This runs in a sync thread and puts events onto the async queue.
    """
    print(f"Starting C++ executable: {CPP_EXECUTABLE}")
    
    try:
        # Start the C++ program and capture its stdout
        process = subprocess.Popen(
            [CPP_EXECUTABLE], 
            stdout=subprocess.PIPE, 
            stderr=subprocess.STDOUT, 
            bufsize=1, 
            universal_newlines=True
        )
        
        # Read the output line by line (BLOCKING READ)
        for line in iter(process.stdout.readline, ''):
            # Print the line to the Python server's console for debugging
            print(f"[CPP OUT] {line.strip()}") 
            
            # Check for tag detection output
            if "Data:" in line:
                print(">>>>> RFID TAG DATA DETECTED! Pushing event to queue...")
                
                # Put the event into the async queue
                # This call is safe because asyncio.Queue.put_nowait is used
                event_queue.put_nowait("rfid chafon detected")
                
        process.wait()

    except FileNotFoundError:
        print(f"ERROR: C++ executable not found at {CPP_EXECUTABLE}. Check your path!")
    except Exception as e:
        print(f"An error occurred while running the C++ process: {e}")


# --- WebSocket Broadcaster (Asynchronous Background Task) ---

async def broadcast_messages():
    """
    Runs as a background task in the FastAPI event loop.
    It waits for items in the queue and broadcasts them to all active clients.
    """
    print("Starting WebSocket broadcaster task...")
    while True:
        # Wait for an event from the C++ monitor thread
        message = await event_queue.get() 
        
        # Broadcast to all connected WebSockets
        for websocket in list(active_websockets): 
            try:
                await websocket.send_text(message) 
            except RuntimeError:
                active_websockets.discard(websocket)


# --- FastAPI Routes ---

@app.on_event("startup")
async def startup_event():
    """Start the C++ monitor thread and the WebSocket broadcaster task."""
    # 1. Start the C++ monitor in a dedicated thread
    monitor_thread = threading.Thread(target=run_cpp_and_monitor)
    monitor_thread.daemon = True
    monitor_thread.start()
    
    # 2. Start the WebSocket broadcaster as a FastAPI background task
    asyncio.create_task(broadcast_messages())


@app.get("/", response_class=HTMLResponse)
async def get_html(request: Request):
    """Serve the HTML client page."""
    try:
        with open("index.html", "r") as f:
            html_content = f.read()
        return HTMLResponse(content=html_content, status_code=200)
    except FileNotFoundError:
        return HTMLResponse(content="<h1>index.html not found!</h1>", status_code=404)


@app.websocket("/ws")
async def websocket_endpoint(websocket: WebSocket):
    """The WebSocket endpoint for the client connection."""
    await websocket.accept()
    active_websockets.add(websocket)
    print(f"New client connected. Total clients: {len(active_websockets)}")
    
    try:
        # Keep the connection open until the client disconnects
        while True:
            await websocket.receive_text() 
    except Exception:
        pass 
    finally:
        active_websockets.discard(websocket)
        print(f"Client disconnected. Total clients: {len(active_websockets)}")


if __name__ == "__main__":
    # Start the FastAPI server using uvicorn
    # The 'port' parameter is set to the new value (8001)
    uvicorn.run(app, host=HOST, port=PORT)
