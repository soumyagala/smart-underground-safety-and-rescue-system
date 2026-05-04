import { useRef, useEffect } from 'react';
import { Terminal, Copy } from 'lucide-react';
import { motion } from 'framer-motion';

export default function LogPanel({ logs }) {
    const scrollRef = useRef(null);

    useEffect(() => {
        if (scrollRef.current) {
            scrollRef.current.scrollTop = scrollRef.current.scrollHeight;
        }
    }, [logs]);

    const copyLogs = () => {
        const text = logs.map(l => `[${l.time}] ${l.text}`).join('\n');
        navigator.clipboard.writeText(text);
    };

    return (
        <motion.div
            initial={{ opacity: 0, x: -20 }}
            animate={{ opacity: 1, x: 0 }}
            className="glass-panel p-0 rounded-2xl flex flex-col flex-1 overflow-hidden"
        >
            <div className="bg-gray-50 border-b border-gray-200 p-4 flex justify-between items-center">
                <h2 className="text-sm font-semibold text-gray-700 flex items-center gap-2">
                    <Terminal size={16} className="text-gray-500" /> Raw Packet Stream
                </h2>
                <button
                    onClick={copyLogs}
                    className="text-gray-400 hover:text-primary transition-colors"
                    title="Copy Logs"
                >
                    <Copy size={16} />
                </button>
            </div>

            <div
                ref={scrollRef}
                className="flex-1 overflow-y-auto p-4 bg-[#1e1e1e] font-mono text-xs text-green-400"
                style={{ scrollbarColor: '#FF6B00 #1e1e1e', scrollbarWidth: 'thin', maxHeight: '500px' }}
            >
                {logs.length === 0 ? (
                    <div className="text-gray-500 italic">Waiting for incoming data...</div>
                ) : (
                    logs.map((log, i) => (
                        <div key={i} className="mb-1 opacity-90 hover:opacity-100">
                            <span className="text-gray-500">[{log.time}]</span> {log.text}
                        </div>
                    ))
                )}
            </div>
        </motion.div>
    );
}
