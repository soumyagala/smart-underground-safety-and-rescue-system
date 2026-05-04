'use client';

import { useRef, useState, useEffect, useCallback } from 'react';
import { Play, Square, Wifi, WifiOff, Camera, User, CheckCircle, AlertCircle, Video } from 'lucide-react';
import { Spinner } from '../Loading';

interface LiveVideoPanelProps {
  isActive: boolean;
  onFrameCapture?: (frame: string) => void;
  onSnapshotCapture?: (frame: string) => void;
  identifiedWorker?: { name: string; employee_id: string } | null;
  attendanceMarked?: boolean;
  showSnapshotButton?: boolean;
  isCapturing?: boolean;
}

const API_URL = process.env.NEXT_PUBLIC_API_URL || 'http://localhost:8080';

export function LiveVideoPanel({
  isActive,
  onFrameCapture,
  onSnapshotCapture,
  identifiedWorker,
  attendanceMarked,
  showSnapshotButton = false,
  isCapturing = false,
}: LiveVideoPanelProps) {
  const [isStreaming, setIsStreaming] = useState(false);
  const [isConnected, setIsConnected] = useState(false);
  const [error, setError] = useState<string | null>(null);
  const [currentFrame, setCurrentFrame] = useState<string | null>(null);
  const [useBrowserCamera, setUseBrowserCamera] = useState(false);
  const [browserCameraActive, setBrowserCameraActive] = useState(false);

  // Camera state
  const [browserCameras, setBrowserCameras] = useState<MediaDeviceInfo[]>([]);
  const [serverCameras, setServerCameras] = useState<{ index: number; name: string }[]>([]);
  const [selectedBrowserCameraId, setSelectedBrowserCameraId] = useState<string>('');
  const [selectedServerCameraId, setSelectedServerCameraId] = useState<number>(0);

  const wsRef = useRef<WebSocket | null>(null);
  const reconnectTimeoutRef = useRef<NodeJS.Timeout | null>(null);
  const videoRef = useRef<HTMLVideoElement | null>(null);
  const canvasRef = useRef<HTMLCanvasElement | null>(null);
  const mediaStreamRef = useRef<MediaStream | null>(null);

  const onFrameCaptureRef = useRef(onFrameCapture);
  onFrameCaptureRef.current = onFrameCapture;

  // Get WebSocket URL
  const getWebSocketUrl = () => {
    const wsProtocol = window.location.protocol === 'https:' ? 'wss:' : 'ws:';
    const apiHost = API_URL.replace(/^https?:\/\//, '');
    return `${wsProtocol}//${apiHost}/ws/video`;
  };

  const loadServerCameras = useCallback(async () => {
    try {
      const response = await fetch(`${API_URL}/video/cameras`);
      const data = await response.json();
      if (data.success && Array.isArray(data.cameras)) {
        setServerCameras(data.cameras);
        if (data.cameras.length > 0) {
          const currentExists = data.cameras.some((c: { index: number }) => c.index === selectedServerCameraId);
          if (!currentExists) setSelectedServerCameraId(data.cameras[0].index);
        }
      }
    } catch (err) {
      console.error('Failed to load server cameras:', err);
    }
  }, [selectedServerCameraId]);

  const switchServerCamera = async (index: number) => {
    try {
      setSelectedServerCameraId(index);
      await fetch(`${API_URL}/video/switch`, {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json',
        },
        body: JSON.stringify({ index }),
      });
      // The websocket stream will automatically reconnect or continue with the new source
    } catch (err) {
      console.error('Failed to switch server camera:', err);
      setError('Failed to switch server camera.');
    }
  };

  // Connect to WebSocket
  const connectWebSocket = useCallback(() => {
    if (wsRef.current?.readyState === WebSocket.OPEN) {
      return;
    }

    const wsUrl = getWebSocketUrl();
    console.log('Connecting to WebSocket:', wsUrl);

    try {
      const ws = new WebSocket(wsUrl);
      wsRef.current = ws;

      ws.onopen = () => {
        console.log('WebSocket connected');
        setIsConnected(true);
        setError(null);
        loadServerCameras();
      };

      ws.onmessage = (event) => {
        try {
          const data = JSON.parse(event.data);

          if (data.type === 'frame' && data.frame) {
            const frameData = `data:image/jpeg;base64,${data.frame}`;
            setCurrentFrame(frameData);

            if (isActive) {
              onFrameCaptureRef.current?.(frameData);
            }
          } else if (data.type === 'heartbeat') {
            // Heartbeat received
          } else if (data.error) {
            setError(data.error);
          }
        } catch (e) {
          console.error('Failed to parse WebSocket message:', e);
        }
      };

      ws.onerror = (event) => {
        setError('Connection error');
        setIsConnected(false);
      };

      ws.onclose = () => {
        setIsConnected(false);
        wsRef.current = null;

        // Only auto-reconnect if it wasn't intentionally stopped
        if (isStreaming) {
          reconnectTimeoutRef.current = setTimeout(() => {
            if (isStreaming) connectWebSocket();
          }, 2000);
        }
      };
    } catch (e) {
      setError('Failed to connect');
    }
  }, [isStreaming, isActive]);

  // Disconnect WebSocket
  const disconnectWebSocket = useCallback(() => {
    if (reconnectTimeoutRef.current) {
      clearTimeout(reconnectTimeoutRef.current);
      reconnectTimeoutRef.current = null;
    }

    if (wsRef.current) {
      wsRef.current.close();
      wsRef.current = null;
    }

    setIsConnected(false);
    setCurrentFrame(null);
  }, []);

  // Start streaming
  const startStreaming = useCallback(() => {
    setIsStreaming(true);
    setError(null);
    connectWebSocket();
  }, [connectWebSocket]);

  // Stop streaming explicitly
  const stopStreaming = useCallback(() => {
    setIsStreaming(false);
    disconnectWebSocket();
    // Explicitly tell the backend to release the camera hardware
    fetch(`${API_URL}/video/stop`, { method: 'POST' }).catch(err =>
      console.error('Failed to stop backend camera:', err)
    );
  }, [disconnectWebSocket]);

  // Auto-start when verification becomes active
  useEffect(() => {
    if (isActive && !isStreaming) {
      startStreaming();
    }
  }, [isActive, isStreaming, startStreaming]);

  // Cleanup function
  const cleanupAllResources = useCallback(() => {
    if (reconnectTimeoutRef.current) {
      clearTimeout(reconnectTimeoutRef.current);
      reconnectTimeoutRef.current = null;
    }
    if (wsRef.current) {
      wsRef.current.close();
      wsRef.current = null;
    }

    // Aggressively stop all tracks
    if (mediaStreamRef.current) {
      mediaStreamRef.current.getTracks().forEach(track => track.stop());
      mediaStreamRef.current = null;
    }

    if (videoRef.current) {
      if (videoRef.current.srcObject) {
        const stream = videoRef.current.srcObject as MediaStream;
        stream.getTracks().forEach(track => track.stop());
      }
      videoRef.current.srcObject = null;
    }
  }, []);

  useEffect(() => {
    // Load server cameras immediately on mount so dropdown is populated
    loadServerCameras();

    const handleBeforeUnload = () => {
      cleanupAllResources();
    };
    window.addEventListener('beforeunload', handleBeforeUnload);
    return () => {
      window.removeEventListener('beforeunload', handleBeforeUnload);
      cleanupAllResources();
    };
  }, [cleanupAllResources, loadServerCameras]);

  // Browser camera API functions
  const loadBrowserCameras = async () => {
    try {
      const devices = await navigator.mediaDevices.enumerateDevices();
      const videoDevices = devices.filter(device => device.kind === 'videoinput');
      setBrowserCameras(videoDevices);
      return videoDevices;
    } catch (err) {
      console.error('Failed to enumerate devices:', err);
      return [];
    }
  };

  const startBrowserCamera = async () => {
    try {
      // Clean up previous streams just in case
      if (mediaStreamRef.current) {
        mediaStreamRef.current.getTracks().forEach(track => track.stop());
      }
      if (videoRef.current && videoRef.current.srcObject) {
        const oldStream = videoRef.current.srcObject as MediaStream;
        oldStream.getTracks().forEach(track => track.stop());
      }

      // First, get explicit permission to trigger the Chrome popup.
      // This will also unlock the device labels in enumerateDevices().
      const initialStream = await navigator.mediaDevices.getUserMedia({
        video: true // General request first to invoke permission prompt
      });

      if (videoRef.current) {
        videoRef.current.srcObject = initialStream;
        await videoRef.current.play();
      }
      mediaStreamRef.current = initialStream;
      setBrowserCameraActive(true);
      setError(null);

      const availableCameras = await loadBrowserCameras();
      if (availableCameras.length > 0) {
        // Find which camera was actually chosen
        const activeTrack = initialStream.getVideoTracks()[0];
        const activeDevice = availableCameras.find(cam => cam.label === activeTrack.label);

        if (activeDevice) {
          setSelectedBrowserCameraId(activeDevice.deviceId);
        } else {
          setSelectedBrowserCameraId(availableCameras[0].deviceId);
        }
      }
    } catch (err) {
      console.error('Camera access denied or failed:', err);
      setError('Camera access denied. Please allow permissions.');
    }
  };

  const switchBrowserCamera = async (deviceId: string) => {
    try {
      if (mediaStreamRef.current) {
        mediaStreamRef.current.getTracks().forEach(track => track.stop());
        mediaStreamRef.current = null;
      }

      if (videoRef.current) {
        if (videoRef.current.srcObject) {
          const oldStream = videoRef.current.srcObject as MediaStream;
          oldStream.getTracks().forEach(track => track.stop());
        }
        videoRef.current.srcObject = null;
      }

      const stream = await navigator.mediaDevices.getUserMedia({
        video: { deviceId: { exact: deviceId }, width: { ideal: 1280 }, height: { ideal: 720 } }
      });

      mediaStreamRef.current = stream;

      if (videoRef.current) {
        videoRef.current.srcObject = stream;
        await videoRef.current.play();
      }

      setSelectedBrowserCameraId(deviceId);
      setError(null);
      setBrowserCameraActive(true);
    } catch (err) {
      console.error('Failed to switch camera:', err);
      setError('Failed to switch camera.');
    }
  };

  const stopBrowserCamera = useCallback(() => {
    if (mediaStreamRef.current) {
      mediaStreamRef.current.getTracks().forEach(track => track.stop());
      mediaStreamRef.current = null;
    }
    if (videoRef.current) {
      if (videoRef.current.srcObject) {
        const stream = videoRef.current.srcObject as MediaStream;
        stream.getTracks().forEach(track => track.stop());
      }
      videoRef.current.srcObject = null;
    }
    setBrowserCameraActive(false);
  }, []);

  const captureBrowserFrame = useCallback((): string | null => {
    if (!videoRef.current || !canvasRef.current) return null;

    const video = videoRef.current;
    const canvas = canvasRef.current;
    const ctx = canvas.getContext('2d');

    if (!ctx) return null;

    canvas.width = video.videoWidth || 640;
    canvas.height = video.videoHeight || 480;
    ctx.drawImage(video, 0, 0);

    return canvas.toDataURL('image/jpeg', 0.8);
  }, []);

  const toggleStream = () => {
    if (useBrowserCamera) {
      if (browserCameraActive) {
        stopBrowserCamera();
      } else {
        startBrowserCamera();
      }
    } else {
      if (isStreaming) {
        stopStreaming();
      } else {
        startStreaming();
      }
    }
  };

  // Continuous frame capture loop for browser camera to trigger detections
  useEffect(() => {
    let animationFrameId: number;
    let lastCaptureTime = 0;
    const CAPTURE_INTERVAL_MS = 1000; // Send frame every 1s for detection

    const captureLoop = (timestamp: number) => {
      if (isActive && useBrowserCamera && browserCameraActive) {
        if (timestamp - lastCaptureTime >= CAPTURE_INTERVAL_MS) {
          const frameData = captureBrowserFrame();
          if (frameData) {
            setCurrentFrame(frameData);
            onFrameCaptureRef.current?.(frameData);
          }
          lastCaptureTime = timestamp;
        }
      }
      animationFrameId = requestAnimationFrame(captureLoop);
    };

    if (isActive && useBrowserCamera && browserCameraActive) {
      animationFrameId = requestAnimationFrame(captureLoop);
    }

    return () => {
      if (animationFrameId) {
        cancelAnimationFrame(animationFrameId);
      }
    };
  }, [isActive, useBrowserCamera, browserCameraActive, captureBrowserFrame]);

  // Handle snapshot capture
  const handleSnapshotCapture = useCallback(async () => {
    let frameToCapture = currentFrame;

    if (useBrowserCamera && browserCameraActive) {
      frameToCapture = captureBrowserFrame();
      if (frameToCapture) {
        setCurrentFrame(frameToCapture);
      }
    }

    if (frameToCapture && onSnapshotCapture) {
      try {
        await onSnapshotCapture(frameToCapture);
      } catch (err) {
        setError(`Detection failed: ${err instanceof Error ? err.message : String(err)}`);
      }
    } else {
      if (!frameToCapture) {
        setError('No video frame available. Please start the camera first.');
      }
    }
  }, [currentFrame, onSnapshotCapture, useBrowserCamera, browserCameraActive, captureBrowserFrame]);

  return (
    <div className="flex flex-col gap-3">
      <canvas ref={canvasRef} className="hidden" />

      <div className="relative aspect-video bg-stone-900 rounded-xl overflow-hidden">
        {useBrowserCamera && (
          <video
            ref={videoRef}
            autoPlay
            playsInline
            muted
            width="640"
            height="480"
            className={`w-full h-full object-cover ${browserCameraActive ? 'block' : 'hidden'}`}
          />
        )}

        {!useBrowserCamera && currentFrame ? (
          <img
            src={currentFrame}
            alt="Live video feed"
            className="w-full h-full object-cover"
          />
        ) : null}

        {!browserCameraActive && !currentFrame && (
          <div className="absolute inset-0 flex items-center justify-center">
            {isStreaming ? (
              <div className="text-center text-white">
                <Spinner size="lg" className="mx-auto mb-4" />
                <p>Connecting to camera...</p>
              </div>
            ) : (
              <div className="absolute inset-0 flex flex-col items-center justify-center bg-stone-900/80 backdrop-blur-sm z-10 transition-opacity duration-500">
                <Camera className="w-16 h-16 text-stone-500 mb-4" />
                <p className="text-stone-300">Click Start to begin detection</p>
              </div>
            )}
          </div>
        )}

        {(isStreaming || browserCameraActive) && (
          <>
            <div className="absolute top-3 left-3 flex items-center gap-2 bg-red-600 text-white px-3 py-1 rounded-full text-sm font-medium">
              <span className="w-2 h-2 bg-white rounded-full animate-pulse" />
              LIVE {useBrowserCamera ? '(Browser)' : '(Server)'}
            </div>

            <div className={`absolute top-3 right-3 flex items-center gap-2 px-3 py-1 rounded-full text-sm ${(useBrowserCamera ? browserCameraActive : isConnected) ? 'bg-green-600/90 text-white' : 'bg-yellow-600/90 text-white'
              }`}>
              {(useBrowserCamera ? browserCameraActive : isConnected) ? <Wifi size={14} /> : <WifiOff size={14} />}
              {(useBrowserCamera ? browserCameraActive : isConnected) ? 'Connected' : 'Reconnecting...'}
            </div>
          </>
        )}

        {isActive && isStreaming && (
          <div className="absolute inset-0 border-4 border-orange-500 animate-pulse rounded-xl pointer-events-none" />
        )}

        {identifiedWorker && (
          <div className="absolute bottom-3 left-3 right-3 bg-green-600/95 text-white p-3 rounded-lg">
            <div className="flex items-center gap-3">
              <div className="w-12 h-12 rounded-full bg-white/20 flex items-center justify-center">
                <User size={28} />
              </div>
              <div className="flex-1">
                <p className="font-bold text-lg">{identifiedWorker.name}</p>
                <p className="text-sm text-green-100">ID: {identifiedWorker.employee_id}</p>
              </div>
              {attendanceMarked && (
                <div className="flex flex-col items-center gap-1 bg-white/20 px-3 py-2 rounded-lg">
                  <CheckCircle size={24} />
                  <span className="text-xs font-semibold">ATTENDANCE</span>
                  <span className="text-xs">MARKED</span>
                </div>
              )}
            </div>
          </div>
        )}

        {error && (
          <div className="absolute bottom-3 left-3 right-3 bg-red-600/95 text-white p-3 rounded-lg">
            <div className="flex items-center gap-2">
              <AlertCircle size={20} />
              <span>{error}</span>
            </div>
          </div>
        )}
      </div>

      {/* Camera Selection Dropdown */}
      <div className="flex gap-2 p-1 bg-stone-100 rounded-lg">
        {useBrowserCamera && browserCameraActive && browserCameras.length > 0 && (
          <select
            className="flex-1 py-2 px-3 rounded-md text-sm font-medium text-stone-800 bg-white border border-stone-200 outline-none"
            value={selectedBrowserCameraId}
            onChange={(e) => switchBrowserCamera(e.target.value)}
          >
            {browserCameras.map((camera) => (
              <option key={camera.deviceId} value={camera.deviceId}>
                {camera.label || `Camera ${camera.deviceId}`}
              </option>
            ))}
          </select>
        )}

        {!useBrowserCamera && serverCameras.length > 0 && (
          <select
            className="flex-1 py-2 px-3 rounded-md text-sm font-medium text-stone-800 bg-white border border-stone-200 outline-none"
            value={selectedServerCameraId}
            onChange={(e) => switchServerCamera(Number(e.target.value))}
          >
            {serverCameras.map((cam) => (
              <option key={cam.index} value={cam.index}>
                {cam.name}
              </option>
            ))}
          </select>
        )}
      </div>

      <div className="flex gap-2 p-1 bg-stone-100 rounded-lg">
        <button
          onClick={() => {
            if (!useBrowserCamera) return;
            stopBrowserCamera();
            setCurrentFrame(null);
            setUseBrowserCamera(false);
          }}
          className={`flex-1 py-2 px-3 rounded-md text-sm font-medium transition-colors flex items-center justify-center gap-2 ${!useBrowserCamera
            ? 'bg-white text-orange-600 shadow-sm'
            : 'text-stone-600 hover:text-stone-800'
            }`}
        >
          <Wifi size={16} />
          Server Camera
        </button>
        <button
          onClick={() => {
            if (useBrowserCamera) return;
            // First stop the backend stream
            setIsStreaming(false);
            disconnectWebSocket();
            fetch(`${API_URL}/video/stop`, { method: 'POST' }).catch(e => console.error(e));

            setCurrentFrame(null);
            setUseBrowserCamera(true);
          }}
          className={`flex-1 py-2 px-3 rounded-md text-sm font-medium transition-colors flex items-center justify-center gap-2 ${useBrowserCamera
            ? 'bg-white text-orange-600 shadow-sm'
            : 'text-stone-600 hover:text-stone-800'
            }`}
        >
          <Video size={16} />
          Browser Camera
        </button>
      </div>

      <div className="flex gap-2">
        <button
          onClick={toggleStream}
          className={`flex-1 py-3 px-4 rounded-lg font-medium transition-all flex items-center justify-center gap-2 ${(isStreaming || browserCameraActive)
            ? 'bg-red-600 text-white hover:bg-red-700'
            : 'bg-gradient-to-r from-orange-500 to-amber-500 text-white hover:from-orange-600 hover:to-amber-600'
            }`}
        >
          {(isStreaming || browserCameraActive) ? (
            <>
              <Square size={18} />
              Stop Camera
            </>
          ) : (
            <>
              <Play size={18} />
              Start Camera
            </>
          )}
        </button>

        {showSnapshotButton && (isStreaming || browserCameraActive) && (
          <button
            onClick={handleSnapshotCapture}
            disabled={isCapturing}
            className={`py-3 px-4 rounded-lg font-medium transition-all flex items-center justify-center gap-2 ${isCapturing
              ? 'bg-stone-400 text-white cursor-not-allowed'
              : 'bg-gradient-to-r from-blue-500 to-indigo-500 text-white hover:from-blue-600 hover:to-indigo-600'
              }`}
            title="Capture snapshot for detection"
          >
            {isCapturing ? (
              <>
                <Spinner size="sm" className="text-white" />
                Detecting...
              </>
            ) : (
              <>
                <Camera size={18} />
                Capture & Detect
              </>
            )}
          </button>
        )}
      </div>
    </div>
  );
}
