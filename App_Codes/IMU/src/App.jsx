import { useState, useEffect, useRef, useCallback } from 'react';
import Navbar from './components/Navbar';
import StatusCards from './components/StatusCards';
import TimeSeriesCharts from './components/TimeSeriesCharts';
import IMUSphere from './components/IMUSphere';
import SerialConnector from './components/SerialConnector';
import LogPanel from './components/LogPanel';
import SerialCommandConsole from './components/SerialCommandConsole';
import { serialManager } from './utils/serialReader';
import { generateRandomData, generateRawLine } from './utils/mockDataGenerator';
import { DataBuffer } from './utils/dataBuffer';

function App() {
  const [isConnected, setIsConnected] = useState(false);
  const [useMock, setUseMock] = useState(false);
  const [latestData, setLatestData] = useState(null);
  const [logs, setLogs] = useState([]);
  const [packetsPerSec, setPacketsPerSec] = useState(0);
  const [chartBuffer, setChartBuffer] = useState({ imu: [], environment: [], health: [], system: [] });

  // Data buffer refs
  const dataBuffer = useRef(new DataBuffer(200));
  const packetCountRef = useRef(0);
  // Ref to always-latest handleData to avoid stale closure in setInterval
  const handleDataRef = useRef(null);

  useEffect(() => {
    // Packet counter interval
    const interval = setInterval(() => {
      setPacketsPerSec(packetCountRef.current);
      packetCountRef.current = 0;
    }, 1000);
    return () => clearInterval(interval);
  }, []);

  useEffect(() => {
    let mockInterval;
    if (useMock && !isConnected) {
      mockInterval = setInterval(() => {
        const fakeData = generateRandomData();
        const rawLine = generateRawLine(fakeData);
        // Always call latest version of handleData via ref
        if (handleDataRef.current) handleDataRef.current(fakeData, rawLine);
      }, 100);
    }
    return () => clearInterval(mockInterval);
  }, [useMock, isConnected]);

  const handleData = useCallback((parsedData, rawLine) => {
    setLatestData(parsedData);
    dataBuffer.current.push(parsedData);
    packetCountRef.current += 1;

    // Deep copy inner arrays so React detects the change
    const b = dataBuffer.current.buffer;
    setChartBuffer({
      imu: [...b.imu],
      environment: [...b.environment],
      health: [...b.health],
      system: [...b.system],
    });

    setLogs(prev => {
      const newLogs = [...prev, { time: new Date().toLocaleTimeString(), text: rawLine }];
      if (newLogs.length > 100) return newLogs.slice(newLogs.length - 100);
      return newLogs;
    });
  }, []);

  // Keep the ref always pointing to the latest handleData
  useEffect(() => { handleDataRef.current = handleData; }, [handleData]);

  const handleConnect = async () => {
    try {
      await serialManager.connect(handleData, () => setIsConnected(false));
      setIsConnected(true);
      setUseMock(false);
    } catch (err) {
      console.error(err);
      // Fallback to mock data if connection fails or user cancels
      alert("Serial connection failed or cancelled. You can enable mock data mode.");
    }
  };

  const handleDisconnect = async () => {
    await serialManager.disconnect();
    setIsConnected(false);
  };

  const handleSendCommand = async (value) => {
    // Delegates directly to Web Serial writer — does not block telemetry read loop
    await serialManager.sendCommand(value);
  };

  const currentBuffer = chartBuffer;

  return (
    <div className="min-h-screen flex flex-col pt-16">
      <Navbar
        isConnected={isConnected || useMock}
        packetsPerSec={packetsPerSec}
        isMock={useMock}
      />

      <main className="flex-1 p-6 grid grid-cols-1 lg:grid-cols-12 gap-6 max-w-[1600px] mx-auto w-full">
        {/* Left Column: Connection & Logs */}
        <div className="lg:col-span-3 flex flex-col gap-6">
          <SerialConnector
            isConnected={isConnected}
            useMock={useMock}
            onConnect={handleConnect}
            onDisconnect={handleDisconnect}
            onToggleMock={() => setUseMock(!useMock)}
          />
          <LogPanel logs={logs} />
          <SerialCommandConsole
            isConnected={isConnected}
            onSendCommand={handleSendCommand}
          />
        </div>

        {/* Center/Right Column: Main Dashboard */}
        <div className="lg:col-span-9 flex flex-col gap-6">
          <StatusCards data={latestData} />

          <div className="grid grid-cols-1 lg:grid-cols-2 gap-6 h-[400px]">
            <IMUSphere data={latestData} />
            <TimeSeriesCharts buffer={currentBuffer} />
          </div>
        </div>
      </main>
    </div>
  );
}

export default App;
