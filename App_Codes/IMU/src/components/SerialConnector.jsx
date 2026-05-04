import { motion } from 'framer-motion';
import { Play, Square, Plug, ListOrdered } from 'lucide-react';

export default function SerialConnector({ isConnected, useMock, onConnect, onDisconnect, onToggleMock }) {
    return (
        <motion.div
            className="glass-panel p-5 rounded-2xl flex flex-col gap-4"
            initial={{ opacity: 0, x: -20 }}
            animate={{ opacity: 1, x: 0 }}
        >
            <div className="flex items-center justify-between">
                <h2 className="text-lg font-semibold text-gray-800 flex items-center gap-2">
                    <Plug size={20} className="text-primary" /> Connection Panel
                </h2>
                <div className={`w-3 h-3 rounded-full ${isConnected ? 'bg-green-500 glow-green' : useMock ? 'bg-orange-500 glow-orange' : 'bg-red-500'}`} />
            </div>

            <p className="text-sm text-gray-500">
                Connect to helmet via Serial Interface (COM3 @ 115200)
            </p>

            <div className="flex flex-col gap-2 mt-2">
                {!isConnected ? (
                    <button
                        onClick={onConnect}
                        className="bg-primary hover:bg-secondary text-white font-medium py-2.5 px-4 rounded-xl transition-all shadow-md hover:shadow-lg flex items-center justify-center gap-2"
                    >
                        <Play size={18} /> Connect to Device
                    </button>
                ) : (
                    <button
                        onClick={onDisconnect}
                        className="bg-red-500 hover:bg-red-600 text-white font-medium py-2.5 px-4 rounded-xl transition-all shadow-md hover:shadow-lg flex items-center justify-center gap-2"
                    >
                        <Square size={18} /> Disconnect
                    </button>
                )}

                <button
                    onClick={onToggleMock}
                    disabled={isConnected}
                    className={`py-2.5 px-4 rounded-xl font-medium transition-all flex items-center justify-center gap-2 border 
            ${useMock ? 'bg-orange-100 text-orange-700 border-orange-300' : 'bg-gray-50 text-gray-600 border-gray-200 hover:bg-gray-100'} 
            ${isConnected ? 'opacity-50 cursor-not-allowed' : ''}`}
                >
                    <ListOrdered size={18} />
                    {useMock ? 'Disable Mock Data' : 'Enable Mock Data'}
                </button>
            </div>

            {!isConnected && !useMock && (
                <div className="mt-2 bg-red-50 text-red-600 text-xs p-3 rounded-lg border border-red-200">
                    ⚠️ Disconnected. Please connect hardware or enable Mock Data.
                </div>
            )}
        </motion.div>
    );
}
