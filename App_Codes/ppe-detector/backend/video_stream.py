"""
Video streaming module with OpenCV fallback + Roboflow InferencePipeline for PPE detection.
Streams annotated video frames via WebSocket. Falls back to plain OpenCV when inference pkg unavailable.
"""
import asyncio
import base64
import time
import cv2
import numpy as np
from typing import Optional, Callable, List, Dict
from datetime import datetime
from threading import Thread, Event, Lock
from queue import Queue, Empty

try:
    from inference import InferencePipeline
    INFERENCE_PIPELINE_AVAILABLE = True
except ImportError:
    INFERENCE_PIPELINE_AVAILABLE = False
    print("Warning: inference package not installed. Using raw OpenCV stream without ML detection.")


import time as _time

_camera_cache = {"devices": [], "timestamp": 0}

def list_camera_devices() -> List[Dict]:
    """
    Enumerate all connected camera devices.
    Returns list of dicts with 'index' and 'name' keys.
    Uses WMI on Windows to get real device names (e.g. 'Logitech C270 HD Webcam').
    Results are cached for 5 minutes to prevent hardware polling which drops FPS and blinks LEDs.
    """
    global _camera_cache
    
    # Return cached devices if less than 5 minutes old
    now = _time.time()
    if _camera_cache["devices"] and (now - _camera_cache["timestamp"] < 300):
        return _camera_cache["devices"]
        
    # Try to get real device names from Windows WMI
    wmi_names = []
    try:
        import subprocess
        result = subprocess.run(
            ["powershell", "-NoProfile", "-Command",
             "Get-PnpDevice -Class Camera | Where-Object {$_.Status -eq 'OK'} | Select-Object -ExpandProperty FriendlyName"],
            capture_output=True, text=True, timeout=5
        )
        if result.returncode == 0:
            wmi_names = [line.strip() for line in result.stdout.strip().splitlines() if line.strip()]
    except Exception:
        pass  # WMI unavailable - use generic names

    devices = []
    name_idx = 0
    for i in range(8):
        cap = cv2.VideoCapture(i, cv2.CAP_DSHOW)
        if cap.isOpened():
            ret, _ = cap.read()
            cap.release()
            if ret:
                # Use WMI name if available, else generic fallback
                if name_idx < len(wmi_names):
                    label = "Camera %d - %s" % (i, wmi_names[name_idx])
                    name_idx += 1
                elif i == 0:
                    label = "Camera 0 - Built-in Webcam"
                else:
                    label = "Camera %d" % i
                devices.append({"index": i, "name": label})
        else:
            cap.release()
            if i > 2 and len(devices) > 0:
                break
                
    _camera_cache["devices"] = devices
    _camera_cache["timestamp"] = now
    return devices


def get_camera_name(index: int) -> str:
    """Get a human-readable name for a camera by index."""
    devices = list_camera_devices()
    for d in devices:
        if d["index"] == index:
            return d["name"]
    return f"Camera {index}"


class VideoStreamProcessor:
    """
    Handles real-time video streaming with optional PPE detection.
    Uses Roboflow InferencePipeline when available, falls back to raw OpenCV.
    Supports clean camera switching between built-in webcam and Logitech C270.
    """

    def __init__(
        self,
        api_key: str = "e96XmSjaw1rrek7TBBxu",
        model_id: str = "ppe-0.3-urmh4/1",
        max_fps: int = 15,
    ):
        self.api_key = api_key
        self.model_id = model_id
        self.max_fps = max_fps
        self.current_source = 0

        self.pipeline: Optional[InferencePipeline] = None
        self.is_running = False
        self.stop_event = Event()
        self._lock = Lock()

        # Queue for frames to send to clients
        self.frame_queue: Queue = Queue(maxsize=30)

        # Latest detection results
        self.latest_result = None
        self.latest_frame = None

        # Callbacks
        self.on_violation_callback: Optional[Callable] = None

        # Colors for bounding boxes (BGR format for OpenCV)
        self.colors = {
            "Helmet": (0, 200, 0),
            "Vest": (0, 255, 0),
            "Goggles": (0, 180, 80),
            "Gloves": (0, 160, 60),
            "Mask": (0, 140, 100),
            "Safety Shoes": (0, 120, 80),
            "NO Helmet": (0, 0, 255),
            "NO Vest": (0, 60, 255),
            "NO Goggles": (80, 50, 255),
            "NO Gloves": (100, 80, 255),
            "NO Mask": (120, 100, 255),
            "NO Safety Shoes": (140, 120, 255),
            "default": (128, 128, 128),
        }

    def _normalize_label(self, label: str) -> str:
        label_lower = label.lower().strip()
        if label_lower in ["helmet", "hardhat", "hard hat", "hard-hat"]:
            return "Helmet"
        if label_lower in ["vest", "safety vest", "safety-vest", "hi-vis", "high-vis"]:
            return "Vest"
        if label_lower in ["goggles", "safety goggles", "glasses", "safety glasses"]:
            return "Goggles"
        if label_lower in ["gloves", "glove", "safety gloves"]:
            return "Gloves"
        if label_lower in ["mask", "face mask", "dust mask", "respirator"]:
            return "Mask"
        if label_lower in ["shoes", "safety shoes", "safety shoe", "boots", "safety boots"]:
            return "Safety Shoes"
        if label_lower in ["no helmet", "no-helmet", "no_helmet", "missing helmet"]:
            return "NO Helmet"
        if label_lower in ["no vest", "no-vest", "no_vest", "missing vest"]:
            return "NO Vest"
        if label_lower in ["no goggles", "no-goggles", "no_goggles"]:
            return "NO Goggles"
        if label_lower in ["no gloves", "no-gloves", "no_gloves", "no glove"]:
            return "NO Gloves"
        if label_lower in ["no mask", "no-mask", "no_mask"]:
            return "NO Mask"
        if label_lower in ["no shoes", "no-shoes", "no_shoes", "no safety shoes"]:
            return "NO Safety Shoes"
        return label

    def _is_violation(self, label: str) -> bool:
        return label.startswith("NO ")

    def _draw_detections(self, frame: np.ndarray, predictions: list) -> tuple:
        """Draw bounding boxes on frame and return detection lists."""
        detections = []
        violations = []

        for pred in predictions:
            if not isinstance(pred, dict):
                continue

            x = pred.get("x", 0)
            y = pred.get("y", 0)
            width = pred.get("width", 0)
            height = pred.get("height", 0)
            x1 = max(0, int(x - width / 2))
            y1 = max(0, int(y - height / 2))
            x2 = int(x + width / 2)
            y2 = int(y + height / 2)

            raw_label = pred.get("class", pred.get("label", "unknown"))
            label = self._normalize_label(raw_label)
            confidence = pred.get("confidence", 0.0)

            if label.lower() == "person":
                continue

            is_violation = self._is_violation(label)
            color = self.colors.get(label, self.colors["default"])

            cv2.rectangle(frame, (x1, y1), (x2, y2), color, 2)

            text = f"{label} {confidence:.2f}"
            (tw, th), _ = cv2.getTextSize(text, cv2.FONT_HERSHEY_SIMPLEX, 0.5, 2)
            cv2.rectangle(frame, (x1, y1 - th - 10), (x1 + tw + 10, y1), color, -1)
            text_color = (255, 255, 255) if is_violation else (0, 0, 0)
            cv2.putText(frame, text, (x1 + 5, y1 - 5), cv2.FONT_HERSHEY_SIMPLEX, 0.5, text_color, 2)

            det = {"label": label, "confidence": confidence, "bbox": [x1, y1, x2, y2], "is_violation": is_violation}
            detections.append(det)
            if is_violation:
                violations.append(det)

        return detections, violations

    def _add_overlay(self, frame: np.ndarray, violations: list, camera_name: str = "") -> None:
        """Add timestamp, status, and camera name overlay to frame."""
        timestamp = datetime.now().strftime("%Y-%m-%d %H:%M:%S")
        cv2.putText(frame, timestamp, (10, 30), cv2.FONT_HERSHEY_SIMPLEX, 0.7, (255, 255, 255), 2)

        status_color = (0, 200, 0) if len(violations) == 0 else (0, 0, 255)
        status_text = "COMPLIANT" if len(violations) == 0 else f"{len(violations)} VIOLATION(S)"
        cv2.putText(frame, status_text, (10, 60), cv2.FONT_HERSHEY_SIMPLEX, 0.7, status_color, 2)

        if camera_name:
            cv2.putText(frame, camera_name, (10, frame.shape[0] - 10), cv2.FONT_HERSHEY_SIMPLEX, 0.5, (200, 200, 200), 1)

    def _encode_frame(self, frame: np.ndarray) -> str:
        """Encode numpy frame to base64 JPEG string."""
        _, buffer = cv2.imencode(".jpg", frame, [cv2.IMWRITE_JPEG_QUALITY, 80])
        return base64.b64encode(buffer).decode("utf-8")

    def _put_frame(self, frame_b64: str, result: dict) -> None:
        """Non-blocking put into frame queue."""
        try:
            self.frame_queue.put_nowait({"frame": frame_b64, "result": result})
        except Exception:
            pass  # Queue full — skip frame

    # ── InferencePipeline callback ──────────────────────────────────────────
    def _process_prediction(self, result: dict, video_frame) -> None:
        """Callback from InferencePipeline — draw detections and enqueue frame."""
        try:
            if hasattr(video_frame, "numpy_image"):
                frame = video_frame.numpy_image.copy()
            elif hasattr(video_frame, "image"):
                frame = np.array(video_frame.image).copy()
            elif isinstance(video_frame, np.ndarray):
                frame = video_frame.copy()
            else:
                return

            # Use pre-annotated output if available
            if result.get("output_image"):
                out = result["output_image"]
                if hasattr(out, "numpy_image"):
                    frame = out.numpy_image.copy()
                elif isinstance(out, np.ndarray):
                    frame = out.copy()

            predictions = result.get("predictions", result.get("output", []))
            if isinstance(predictions, dict) and "predictions" in predictions:
                predictions = predictions["predictions"]
            if not isinstance(predictions, list):
                predictions = []

            detections, violations = self._draw_detections(frame, predictions)
            self._add_overlay(frame, violations, get_camera_name(self.current_source))

            self.latest_result = {
                "detections": detections,
                "violations": violations,
                "timestamp": datetime.now().strftime("%Y-%m-%d %H:%M:%S"),
                "compliant": len(violations) == 0,
            }
            self.latest_frame = frame

            frame_b64 = self._encode_frame(frame)
            self._put_frame(frame_b64, self.latest_result)

            if violations and self.on_violation_callback:
                self.on_violation_callback(violations, frame_b64)

        except Exception as e:
            print(f"Error processing prediction: {e}")
            import traceback
            traceback.print_exc()

    # ── OpenCV fallback streaming ───────────────────────────────────────────
    def _run_opencv_stream(self, video_source: int) -> None:
        """
        Fallback: stream raw OpenCV frames without ML detection.
        Used when InferencePipeline is not available.
        """
        print(f"[OpenCV] Starting raw stream from camera {video_source}")
        cap = cv2.VideoCapture(video_source, cv2.CAP_DSHOW)

        if not cap.isOpened():
            # Try without DSHOW if DSHOW fails
            cap = cv2.VideoCapture(video_source)

        if not cap.isOpened():
            print(f"[OpenCV] Failed to open camera {video_source}")
            self.is_running = False
            return

        cap.set(cv2.CAP_PROP_FRAME_WIDTH, 1280)
        cap.set(cv2.CAP_PROP_FRAME_HEIGHT, 720)
        cap.set(cv2.CAP_PROP_FPS, self.max_fps)

        frame_interval = 1.0 / self.max_fps
        camera_name = get_camera_name(video_source)
        print(f"[OpenCV] Streaming from: {camera_name}")

        while self.is_running and not self.stop_event.is_set():
            t_start = time.time()
            ret, frame = cap.read()

            if not ret:
                print(f"[OpenCV] Frame read failed from camera {video_source}")
                time.sleep(0.1)
                continue

            self._add_overlay(frame, [], camera_name)
            self.latest_frame = frame

            frame_b64 = self._encode_frame(frame)
            result = {
                "detections": [],
                "violations": [],
                "timestamp": datetime.now().strftime("%Y-%m-%d %H:%M:%S"),
                "compliant": True,
            }
            self.latest_result = result
            self._put_frame(frame_b64, result)

            elapsed = time.time() - t_start
            sleep_time = frame_interval - elapsed
            if sleep_time > 0:
                time.sleep(sleep_time)

        cap.release()
        print(f"[OpenCV] Stream from camera {video_source} stopped cleanly.")

    # ── InferencePipeline thread ────────────────────────────────────────────
    def _run_pipeline(self) -> None:
        """Run the InferencePipeline in a background thread."""
        try:
            self.pipeline.start()
            self.pipeline.join()
        except Exception as e:
            print(f"Pipeline error: {e}")
        finally:
            self.is_running = False
            print("Pipeline thread ended")

    # ── Public API ──────────────────────────────────────────────────────────
    def start(self, video_source: int = 0) -> bool:
        """Start the video streaming pipeline."""
        with self._lock:
            if self.is_running:
                return True

            self.current_source = video_source
            self.stop_event.clear()
            self.is_running = True

        if INFERENCE_PIPELINE_AVAILABLE:
            try:
                self.pipeline = InferencePipeline.init(
                    model_id=self.model_id,
                    api_key=self.api_key,
                    video_reference=video_source,
                    max_fps=self.max_fps,
                    on_prediction=self._process_prediction,
                )
                self._pipeline_thread = Thread(target=self._run_pipeline, daemon=True)
                self._pipeline_thread.start()
                print(f"[InferencePipeline] Started with model {self.model_id}, source: {video_source}")
                return True
            except Exception as e:
                print(f"[InferencePipeline] Failed to start: {e}. Falling back to OpenCV.")

        # OpenCV fallback
        self._pipeline_thread = Thread(
            target=self._run_opencv_stream,
            args=(video_source,),
            daemon=True
        )
        self._pipeline_thread.start()
        print(f"[OpenCV fallback] Started stream from camera {video_source}")
        return True

    def stop(self) -> None:
        """Stop the video streaming pipeline cleanly."""
        with self._lock:
            if not self.is_running:
                return
            self.is_running = False
            self.stop_event.set()

        if self.pipeline:
            try:
                self.pipeline.terminate()
                self.pipeline.join()
            except Exception as e:
                print(f"Error terminating pipeline: {e}")
            self.pipeline = None

        if hasattr(self, "_pipeline_thread") and self._pipeline_thread:
            self._pipeline_thread.join(timeout=3.0)
            self._pipeline_thread = None

        # Drain frame queue
        while not self.frame_queue.empty():
            try:
                self.frame_queue.get_nowait()
            except Empty:
                break

        print("Video stream stopped cleanly")

    def switch_camera(self, new_source: int) -> bool:
        """Cleanly stop the current source and restart on a new camera index."""
        print(f"Switching camera from {self.current_source} to {new_source}")
        self.stop()
        time.sleep(0.3)  # Small pause for OS to release camera
        return self.start(video_source=new_source)

    def get_frame(self, timeout: float = 1.0) -> Optional[dict]:
        """Get the next frame from the queue (blocking)."""
        try:
            return self.frame_queue.get(timeout=timeout)
        except Empty:
            return None

    def get_latest_frame(self) -> Optional[dict]:
        """Get the most recent frame without waiting."""
        if self.latest_frame is not None and self.latest_result is not None:
            return {
                "frame": self._encode_frame(self.latest_frame),
                "result": self.latest_result,
            }
        return None

    @staticmethod
    def list_available_cameras() -> List[Dict]:
        """Return all connected camera devices with index and name."""
        return list_camera_devices()


# Global instance
video_processor: Optional[VideoStreamProcessor] = None


def get_video_processor() -> VideoStreamProcessor:
    """Get or create the global video processor instance."""
    global video_processor
    if video_processor is None:
        video_processor = VideoStreamProcessor()
    return video_processor
