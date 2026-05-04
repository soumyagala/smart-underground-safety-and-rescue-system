I'll rewrite both documents in a clean, well-structured text format.

---

# Raksham Mine Safety System — Complete Documentation

---

## PART 1: Server Startup & Verification Guide

### System Architecture Overview

The project consists of three main components:

**Component 1 — Backend Server (FastAPI)**
Handles database logic, user authentication, AI integration (YOLOv8), and serves on port 8080.

**Component 2 — Frontend Dashboard (Next.js)**
The main web application UI for admins and managers, running on port 3000.

**Component 3 — IMU Visualization (Vite + React)**
A standalone React app for 3D trajectory visualization, running on port 5173.

---

### Step 1: Starting the Backend Server

The backend must be started before the frontend.

1. Open a new terminal (PowerShell or Command Prompt).
2. Navigate to the backend directory:
   cd C:\Projects\Hackathon\SIH2025\Final_SIH_Tsec\ppe-detector\backend
3. Start the FastAPI server:
   py main.py
   Note: Ensure you are using Python 3.12 as configured for this project.
4. Verification: Wait for the terminal to display —
   INFO: Uvicorn running on http://0.0.0.0:8080 (Press CTRL+C to quit)
   If warnings about best.pt appear, the system will gracefully fall back to the generic yolov8m.pt model.

---

### Step 2: Starting the Main Web Frontend (Next.js)

1. Open a second terminal window.
2. Navigate to the frontend directory:
   cd C:\Projects\Hackathon\SIH2025\Final_SIH_Tsec\ppe-detector\nextjs-frontend
3. Start the development server:
   npm run dev
4. Verification: Wait for the terminal to show —
   Ready in Xms and Local: http://localhost:3000
   Important: Confirm that the .env.local file contains NEXT_PUBLIC_API_URL=http://localhost:8080.

---

### Step 3: Starting the IMU App Server

1. Open a third terminal window.
2. Navigate to the IMU directory:
   cd C:\Projects\Hackathon\SIH2025\Final_SIH_Tsec\IMU
3. Start the Vite development server:
   npm run dev
4. Verification: The terminal will output —
   Local: http://localhost:5173/

---

### Step 4: System End-to-End Verification

With all three servers running, follow these steps to confirm full functionality.

**4a. Quick Demo Login Test**
1. Open your browser and go to http://localhost:3000/login.
2. Scroll to the bottom of the login form and click the "Quick Demo — Enter as Super Admin" button.
3. Expected Result: You are instantly redirected to the main dashboard. If the backend is offline or misconfigured, you will see the error — "Backend offline. Start the backend server first."

**4b. Dashboard Rendering Checks**
After logging in, verify the following:

- Navigation: Click through all left sidebar items (Dashboard, Live Cameras, Reports, etc.) and confirm each view loads without 400 or 500 errors.
- Role Transitions: Switch between management tiers (e.g., General Manager vs. Safety Officer) and confirm charts populate. The backend has been patched to resolve ObjectId and RBAC query failures.

**4c. Comprehensive Backend API Test (PowerShell)**
This automated script tests all 59 API endpoints across Reports, Heatmaps, Video Streams, and Authentication.

1. Keep the backend terminal running.
2. Open a new PowerShell window and navigate to the backend folder:
   cd C:\Projects\Hackathon\SIH2025\Final_SIH_Tsec\ppe-detector\backend
3. Run the test script:
   powershell -ExecutionPolicy Bypass -File "$env:TEMP\test_api.ps1"
4. Expected Output at the end of the script:

   TOTAL PASSED : 58 / 59
   TOTAL FAILED :  1 / 59

   Note: The single failure (Dashboard: worker — HTTP 403) is intentional. It is a security design that prevents a Super Admin from impersonating a worker dashboard directly.

---

### Troubleshooting & Known Issues

Port 8000 vs. 8080 Errors
If the frontend reports a network or fetch error, verify that the file nextjs-frontend/.env.local contains NEXT_PUBLIC_API_URL=http://localhost:8080. Do not use port 8000.

Blank PPE Detection Streams
If no bounding boxes appear for helmets or vests, check the backend terminal for model loading warnings. A fallback to yolov8m.pt indicates that best.pt is missing from its designated directory.

MongoDB Timeouts
Ensure the MongoDB daemon is running locally, or confirm that your MongoDB Atlas connection string is active in the backend .env file.

---
---

## PART 2: Safety System — PPE Detection & Attendance

### Overview

A comprehensive safety management system with face recognition-based attendance tracking and PPE (Personal Protective Equipment) detection using computer vision.

---

### Features

- Face Recognition Attendance: Check-in and check-out via webcam using face recognition.
- PPE Detection: Detects helmet, vest, gloves, goggles, mask, and safety shoes.
- Violation Logging: Automatically logs PPE violations with timestamps and captured images.
- Dashboard: Real-time overview of attendance and safety compliance.
- Reports: Generate attendance and violation reports with CSV export.
- Employee Management: Register employees with face recognition enrollment.

---

### Tech Stack

**Backend**
- FastAPI — Python web framework
- MongoDB — Database for attendance, violations, and employee data
- YOLOv8 — PPE detection models
- FaceNet — Face recognition with MTCNN

**Frontend**
- Next.js 16 — React framework
- TypeScript — Type-safe JavaScript
- Tailwind CSS — Utility-first CSS framework
- Zustand — State management

---

### Project Structure

sih-final/
├── backend/
│   ├── main.py            FastAPI application
│   ├── detector.py        ML detection module
│   ├── database.py        MongoDB connection
│   ├── auth.py            JWT authentication
│   ├── schemas.py         Pydantic models
│   ├── requirements.txt   Python dependencies
│   └── .env               Backend environment variables
├── nextjs-frontend/
│   ├── src/
│   │   ├── app/           Next.js pages
│   │   ├── components/    React components
│   │   ├── lib/           API utilities and store
│   │   └── types/         TypeScript types
│   ├── .env.local         Frontend environment variables
│   └── package.json
├── frontend/              Legacy HTML frontend
└── README.md

---

### Models Used

Model 1 — PPE Detection (keremberke/yolov8m-protective-equipment-detection)
Detects: helmet, goggles, glove, mask, shoes.
Also detects violations: no_helmet, no_goggles, no_glove, no_mask, no_shoes.

Model 2 — PPE Detection (Tanishjain9/yolov8n-ppe-detection-6classes)
Detects: Helmet, Vest, Goggles, Gloves, Mask, Safety Shoe.

Model 3 — Face Detection (arnabdhar/YOLOv8-Face-Detection)

Model 4 — Face Recognition: FaceNet via facenet-pytorch.

---

### Prerequisites

- Python 3.10 or higher
- Node.js 18 or higher
- MongoDB (local installation or Atlas)
- CUDA-compatible GPU (recommended for faster ML inference)

---

### Setup Instructions

**Step 1 — Backend Setup**

cd backend
python -m venv venv
venv\Scripts\activate          (Windows)
source venv/bin/activate       (Mac/Linux)
pip install -r requirements.txt

Then edit the .env file with your MongoDB connection string.

**Step 2 — Frontend Setup**

cd nextjs-frontend
npm install

Then edit .env.local with your required settings.

**Step 3 — MongoDB Setup**

Ensure MongoDB is running locally, or update the MONGODB_URI in both .env files.
Default connection string: mongodb://localhost:27017/sih_safety_system

---

### Environment Variables

**Backend (.env)**

MONGODB_URI=mongodb://localhost:27017/sih_safety_system
JWT_SECRET=your-super-secret-jwt-key-change-this-in-production
HOST=0.0.0.0
PORT=8000
CORS_ORIGINS=http://localhost:3000

**Frontend (.env.local)**

MONGODB_URI=mongodb://localhost:27017/sih_safety_system
NEXT_PUBLIC_API_URL=http://localhost:8000
JWT_SECRET=your-super-secret-jwt-key-change-this-in-production
ADMIN_USERNAME=admin
ADMIN_PASSWORD=admin123

---

### Running the Application

**Start Backend**

cd backend
python main.py

Or alternatively:
uvicorn main:app --host 0.0.0.0 --port 8000 --reload

The API will be available at http://localhost:8000.

**Start Frontend**

cd nextjs-frontend
npm run dev

The frontend will be available at http://localhost:3000.

---

### Default Login Credentials

Username: admin
Password: admin123

Important: Change these credentials immediately after the first login.

---

### API Endpoints

**Authentication**
POST   /auth/login          Admin login
GET    /auth/verify         Verify token

**Employees**
GET    /employees                        List all employees
POST   /employees                        Create employee
PUT    /employees/{id}                   Update employee
DELETE /employees/{id}                   Delete employee
POST   /employees/{id}/register-face     Register face for employee

**Attendance**
POST   /attendance/check-in     Check-in with face recognition
POST   /attendance/check-out    Check-out with face recognition
GET    /attendance               Get all attendance records
GET    /attendance/today         Get today's attendance

**Detection**
POST   /detect              Detect PPE and faces
POST   /detect-and-log      Detect and log violations

**Violations**
GET    /violations          Get all violation records
GET    /violations/today    Get today's violations

**Dashboard & Reports**
GET    /dashboard/stats           Dashboard statistics
GET    /reports/attendance         Attendance report
GET    /reports/violations         Violations report

---

### PPE Detection Labels

Helmet, Vest, Goggles, Gloves, Mask, Safety Shoe — displayed in GREEN — PPE is worn correctly.
NO Helmet, NO Goggles, NO Gloves, etc. — displayed in RED — PPE is missing (violation).
Face — displayed in YELLOW — Detected face, with name shown if recognized.

---

### Camera Support

- Webcam: Real-time capture using the browser's media API (Logitech C720 supported).
- File Upload: Upload images as a fallback when a webcam is unavailable.

---

### Troubleshooting

Camera Not Working
Check browser permissions for camera access. Ensure no other application is using the camera. Try refreshing the page.

Face Not Recognized
Ensure good lighting and that the face is clearly visible in frame. Re-register the face if recognition continues to fail.

Backend Errors
Check the MongoDB connection status. Verify all dependencies are installed. Check GPU drivers if using CUDA acceleration.

---

### Additional Notes

- The first run will automatically download models from HuggingFace (approximately 200 MB).
- Face recognition requires employee faces to be registered before use.
- CUDA (GPU) is used automatically if available, for faster inference.
- Use Python 3.10 or higher. Python 3.14 is not yet supported by all required packages.

---

### License

MIT License