import asyncio
import websockets
import json

async def test_ws():
    uri = "ws://127.0.0.1:8000/ws/video"
    print(f"Connecting to {uri}")
    try:
        async with websockets.connect(uri) as websocket:
            print("Connected! Listening for messages...")
            while True:
                response = await websocket.recv()
                try:
                    data = json.loads(response)
                    # Don't print full frame base64
                    if "frame" in data:
                        data["frame"] = f"<base64 string len={len(data['frame'])}>"
                    print(f"Received: {json.dumps(data, indent=2)}")
                    if "error" in data:
                        break
                except json.JSONDecodeError:
                    print(f"Raw string: {response}")
    except Exception as e:
        print(f"WebSocket Error: {e}")

asyncio.run(test_ws())
