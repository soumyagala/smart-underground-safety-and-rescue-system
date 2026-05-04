import { HardHat, Activity, Wifi, WifiOff } from 'lucide-react';
import { motion } from 'framer-motion';

export default function Navbar({ isConnected, packetsPerSec, isMock }) {
    return (
        <motion.nav
            initial={{ y: -100 }}
            animate={{ y: 0 }}
            className="fixed top-0 left-0 right-0 h-16 bg-white/80 backdrop-blur-md border-b border-gray-200 z-50 flex items-center justify-between px-6 shadow-sm"
        >
            <div className="flex items-center gap-3">
                <div className="bg-primary p-2 rounded-lg text-white">
                    <HardHat size={24} />
                </div>
                <h1 className="text-xl font-bold bg-clip-text text-transparent bg-gradient-to-r from-primary to-secondary hidden sm:block">
                    IoT Sentinel Dashboard
                </h1>
            </div>

            <div className="flex items-center gap-6 text-sm font-medium">
                <div className="flex items-center gap-2 text-gray-600 bg-gray-100 py-1.5 px-3 rounded-full">
                    <Activity size={16} className={isConnected ? "text-primary animate-pulse" : ""} />
                    <span>{packetsPerSec} pkt/s</span>
                    {isMock && <span className="text-xs bg-orange-200 text-orange-800 px-2 py-0.5 rounded ml-1">MOCK</span>}
                </div>

                <div className={`flex items-center gap-2 py-1.5 px-3 rounded-full ${isConnected ? 'bg-green-100 text-green-700' : 'bg-red-100 text-red-700'}`}>
                    {isConnected ? <Wifi size={16} /> : <WifiOff size={16} />}
                    <span>{isConnected ? 'Connected' : 'Disconnected'}</span>
                </div>
            </div>
        </motion.nav>
    );
}
