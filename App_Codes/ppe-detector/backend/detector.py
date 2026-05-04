import cv2
import time
import json
import os
from datetime import datetime
from ultralytics import YOLO

class VideoCaptureTimeout:
    """Safely opens camera and releases it."""
    def __init__(self, index=0):
        self.cap = cv2.VideoCapture(index, cv2.CAP_DSHOW)
        if not self.cap.isOpened():
            self.cap = cv2.VideoCapture(index)

    def isOpened(self):
        return self.cap.isOpened()

    def read(self):
        return self.cap.read()

    def release(self):
        self.cap.release()

# Use the custom PPE-trained model (best.pt) instead of generic yolov8m.pt
# best.pt classes: {0: 'Gloves', 1: 'Vest', 2: 'Goggles', 3: 'Helmet', 4: 'mask', 5: 'safety_shoe'}
import pathlib
_best_pt = pathlib.Path(__file__).resolve().parent.parent / "best.pt"
if _best_pt.exists():
    model = YOLO(str(_best_pt))
    print(f"Loaded custom PPE model: {_best_pt}")
else:
    model = YOLO("yolov8m.pt")
    print("WARNING: best.pt not found, falling back to generic yolov8m.pt (no PPE classes!)")
CONFIDENCE_THRESHOLD = 0.25

def evaluate_ppe_5s():
    """
    Grab the latest frame + detections from the already-running live YOLO stream.
    The live stream is NEVER stopped — we simply snapshot what it already has.
    Falls back to a standalone camera capture only if the stream is not running.
    """
    print("[evaluate_ppe_5s] Snapshotting live stream...")

    # Create directories
    base_dir = "logs"
    image_dir = os.path.join(base_dir, "images")
    text_dir = os.path.join(base_dir, "text")
    os.makedirs(base_dir, exist_ok=True)
    os.makedirs(image_dir, exist_ok=True)
    os.makedirs(text_dir, exist_ok=True)
    os.makedirs("screenshots", exist_ok=True)

    annotated_frame = None
    raw_frame = None
    detection_labels = set()  # normalized labels like "Helmet", "Vest", "Safety Shoes"

    # ── Try to grab from the live video stream (preferred path) ──
    try:
        from video_stream import get_video_processor
        vp = get_video_processor()

        if vp.is_running and vp.latest_frame is not None and vp.latest_result is not None:
            print("[evaluate_ppe_5s] Live stream is running — grabbing latest frame.")
            annotated_frame = vp.latest_frame.copy()  # already has bounding boxes
            raw_frame = annotated_frame  # same thing since boxes are drawn on it

            # Extract detection labels from the stream's result
            for det in vp.latest_result.get("detections", []):
                label = det.get("label", "").strip()
                if label:
                    detection_labels.add(label)
                    print(f"  [LIVE] detected: '{label}' conf={det.get('confidence', 0):.3f}")

            print(f"[evaluate_ppe_5s] Got {len(detection_labels)} unique labels from live stream: {detection_labels}")
        else:
            print("[evaluate_ppe_5s] Live stream not running or no frame available — falling back to standalone capture.")
    except Exception as e:
        print(f"[evaluate_ppe_5s] Could not access live stream: {e}")

    # ── Fallback: standalone camera capture if stream wasn't available ──
    if annotated_frame is None:
        print("[evaluate_ppe_5s] Performing standalone 3-second camera capture...")
        cap = VideoCaptureTimeout(0)
        if not cap.isOpened():
            print("Camera failed to open.")
            return {"error": "Camera failed to open"}

        time.sleep(0.5)  # camera warmup
        start_time = time.time()

        while time.time() - start_time < 3.0:
            ret, frame = cap.read()
            if not ret:
                continue
            img_array = frame.copy()
            results = model(img_array, conf=CONFIDENCE_THRESHOLD, verbose=False)[0]

            for box in results.boxes:
                class_id = int(box.cls[0])
                label_name = model.names[class_id].lower()
                conf = float(box.conf[0])

                detected_target = None
                if "helmet" in label_name and "no" not in label_name:
                    detected_target = "Helmet"
                elif "vest" in label_name and "no" not in label_name:
                    detected_target = "Vest"
                elif ("shoe" in label_name or "boot" in label_name) and "no" not in label_name:
                    detected_target = "Safety Shoes"
                elif label_name in ("goggles", "gloves", "mask"):
                    detected_target = label_name.capitalize()

                if detected_target:
                    detection_labels.add(detected_target)
                    x1, y1, x2, y2 = map(int, box.xyxy[0])
                    color = (0, 255, 0)
                    cv2.rectangle(img_array, (x1, y1), (x2, y2), color, 2)
                    cv2.putText(img_array, f"{detected_target} {conf:.2f}", (x1, max(y1 - 10, 0)),
                                cv2.FONT_HERSHEY_SIMPLEX, 0.5, color, 2)

            raw_frame = frame
            annotated_frame = img_array

        cap.release()
        print(f"[evaluate_ppe_5s] Standalone capture done. Labels: {detection_labels}")

    if annotated_frame is None:
        print("Failed to capture any frame.")
        return {"error": "Failed to capture frame"}

    # ── Map detected labels to helmet / vest / shoes booleans ──
    labels_lower = {l.lower() for l in detection_labels}
    helmet_detected = any("helmet" in l for l in labels_lower)
    vest_detected = any("vest" in l for l in labels_lower)
    shoes_detected = any("shoe" in l or "boot" in l for l in labels_lower)

    final_detections = {
        "helmet": helmet_detected,
        "vest": vest_detected,
        "shoes": shoes_detected
    }
    print(f"[evaluate_ppe_5s] Final detections: {final_detections}")

    if annotated_frame is None:
        print("Failed to capture any frame. Exiting.")
        return {"error": "Failed to capture frame"}

    cv2.imwrite("screenshots/img_final.jpg", annotated_frame)
    cv2.imwrite("screenshots/img_final_detected.jpg", annotated_frame)

    # Format the timestamp exactly like ISOString with dashes
    timestamp_str = datetime.now().isoformat().replace(":", "-").split(".")[0]

    detected = []
    not_detected = []
    if final_detections["helmet"]:
        detected.append("Helmet")
    else:
        not_detected.append("Helmet")

    if final_detections["vest"]:
        detected.append("Vest")
    else:
        not_detected.append("Vest")

    if final_detections["shoes"]:
        detected.append("Shoes")
    else:
        not_detected.append("Shoes")
        
    detected = detected if detected else ["None"]
    not_detected = not_detected if not_detected else ["None"]

    # Save Image Plot
    cv2.imwrite(f"logs/images/{timestamp_str}_plot.jpg", annotated_frame)
    # Also save the detection plot in the logs/text folder as requested
    cv2.imwrite(f"logs/text/{timestamp_str}_plot.jpg", annotated_frame)

    log_entry = {
        "worker": "Stavan Sheth",
        "detected": detected,
        "notDetected": not_detected,
        "timestamp": timestamp_str,
        "image": f"/static-logs/text/{timestamp_str}_plot.jpg"
    }

    # Save JSON (persistent history)
    log_file = "logs/detections.json"
    logs = []
    if os.path.exists(log_file):
        try:
            with open(log_file, "r") as f:
                logs = json.load(f)
        except json.JSONDecodeError:
            logs = []

    logs.append(log_entry)
    with open(log_file, "w") as f:
        json.dump(logs, f, indent=4)

    # Save TEXT file
    text_content = f"""Worker: {log_entry['worker']}
Time: {timestamp_str}
Detected: {', '.join(detected)}
Not Detected: {', '.join(not_detected)}
-------------------------------------------
"""
    with open(f"logs/text/{timestamp_str}.txt", "w") as f:
        f.write(text_content)

    # Create exact boolean schema for the frontend verification
    detections_summary = {
        "helmet": final_detections["helmet"],
        "vest": final_detections["vest"],
        "shoes": final_detections["shoes"],
        "gloves": False,
        "goggles": False,
        "mask": False 
    }

    print("DETECTION PAYLOAD GENERATED:", detections_summary)

    # Return exactly what the gate_entries endpoint expects
    return {
        "success": True,
        "worker": log_entry["worker"],
        "detections": detections_summary,
        **log_entry
    }

class PersonDetector:
    def __init__(self, *args, **kwargs):
        self.model = model  # use global model loaded above
        self.conf_threshold = CONFIDENCE_THRESHOLD
        self.valid_targets = {"helmet", "vest", "shoes", "goggles", "safety shoes"}
        self.colors = {}
        # Face registry — populated via register_face()
        self.known_faces: dict = {}

    # ── Face management stubs ────────────────────────────────────────────────
    def register_face(self, face_key: str, image_bytes: bytes, display_name: str = None) -> bool:
        """Register a face. Stub: stores name only (no real embedding)."""
        self.known_faces[face_key] = display_name or face_key
        self._save_known_faces()
        return True

    def get_known_faces(self) -> list:
        """Return list of registered face entries."""
        return [
            {"id": k, "name": v} for k, v in self.known_faces.items()
        ]

    def _save_known_faces(self):
        """Persist known_faces to disk so restarts survive."""
        save_path = os.path.join(os.path.dirname(__file__), "known_faces", "registry.json")
        os.makedirs(os.path.dirname(save_path), exist_ok=True)
        with open(save_path, "w") as f:
            json.dump(self.known_faces, f, indent=2)

    def reload_faces(self):
        """Reload known_faces from disk."""
        save_path = os.path.join(os.path.dirname(__file__), "known_faces", "registry.json")
        if os.path.exists(save_path):
            with open(save_path, "r") as f:
                self.known_faces = json.load(f)
        else:
            self.known_faces = {}

    def process_image(self, image_bytes):
        from PIL import Image
        import numpy as np
        import cv2
        from io import BytesIO

        # Load image
        img = Image.open(BytesIO(image_bytes)).convert("RGB")
        img_array = np.array(img)
        # Convert RGB to BGR for OpenCV
        img_bgr = cv2.cvtColor(img_array, cv2.COLOR_RGB2BGR)

        results = self.model(img_bgr, conf=self.conf_threshold)[0]

        detections = {
            "ppe": [],
            "faces": [],
            "violations": [],
            "summary": {
                "ppe_detected": {},
                "identified_persons": []
            }
        }

        found_items = set()

        for box in results.boxes:
            class_id = int(box.cls[0])
            label_name = self.model.names[class_id].lower()
            conf = float(box.conf[0])

            detected_target = None
            if "helmet" in label_name and "no" not in label_name:
                detected_target = "Helmet"
            elif "vest" in label_name and "no" not in label_name:
                detected_target = "Vest"
            elif "shoe" in label_name and "no" not in label_name:
                detected_target = "Shoes"
            elif "goggle" in label_name and "no" not in label_name:
                detected_target = "Goggles"
            elif label_name in self.valid_targets:
                detected_target = label_name.title()

            if detected_target:
                found_items.add(detected_target)
                detections["ppe"].append({
                    "label": detected_target,
                    "confidence": conf,
                    "is_violation": False
                })
                count = detections["summary"]["ppe_detected"].get(detected_target.lower(), 0)
                detections["summary"]["ppe_detected"][detected_target.lower()] = count + 1

                # Draw bounding box
                x1, y1, x2, y2 = map(int, box.xyxy[0])
                cv2.rectangle(img_bgr, (x1, y1), (x2, y2), (0, 255, 0), 2)
                cv2.putText(img_bgr, f"{detected_target} {conf:.2f}", (x1, max(y1 - 10, 0)), 
                            cv2.FONT_HERSHEY_SIMPLEX, 0.5, (0, 255, 0), 2)

        # Check for missing PPE (Basic checks)
        if "Helmet" not in found_items:
            detections["violations"].append({"label": "NO Helmet"})
        if "Vest" not in found_items:
            detections["violations"].append({"label": "NO Vest"})
        if "Shoes" not in found_items:
            detections["violations"].append({"label": "NO Safety Shoes"})

        # Convert back to PIL
        result_img = Image.fromarray(cv2.cvtColor(img_bgr, cv2.COLOR_BGR2RGB))
        return result_img, detections

if __name__ == "__main__":
    result = evaluate_ppe_5s()
    print(json.dumps(result, indent=2))
