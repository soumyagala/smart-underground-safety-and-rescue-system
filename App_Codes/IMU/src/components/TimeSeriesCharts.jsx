import { LineChart, Line, XAxis, YAxis, CartesianGrid, Tooltip, ResponsiveContainer, Legend } from 'recharts';
import { motion } from 'framer-motion';

const CustomTooltip = ({ active, payload, label }) => {
    if (active && payload && payload.length) {
        const time = new Date(label).toLocaleTimeString();
        return (
            <div className="bg-gray-900 border border-gray-700 p-2 rounded-lg shadow-xl text-white text-xs">
                <p className="font-semibold text-gray-300 mb-1">{time}</p>
                {payload.map((p, i) => (
                    <div key={i} className="flex items-center gap-2">
                        <span style={{ color: p.color }}>●</span>
                        <span>{p.name}: <span className="font-bold">{p.value}</span></span>
                    </div>
                ))}
            </div>
        );
    }
    return null;
};

const formatTime = (time) => {
    return new Date(time).toLocaleTimeString([], { hour12: false, minute: '2-digit', second: '2-digit' });
};

const ChartSection = ({ title, data, lines, yDomain }) => {
    return (
        <div className="bg-white p-4 rounded-xl shadow-sm border border-gray-100 flex flex-col h-[200px]">
            <h3 className="text-sm font-semibold text-gray-600 mb-2">{title}</h3>
            <div className="flex-1 w-full">
                <ResponsiveContainer width="100%" height="100%">
                    <LineChart data={data} margin={{ top: 5, right: 10, left: 10, bottom: 5 }}>
                        <CartesianGrid strokeDasharray="3 3" stroke="rgba(255,107,0,0.1)" vertical={false} />
                        <XAxis
                            dataKey="time"
                            tickFormatter={formatTime}
                            tick={{ fontSize: 10, fill: '#9ca3af' }}
                            minTickGap={30}
                            axisLine={false}
                            tickLine={false}
                        />
                        <YAxis
                            domain={yDomain || ['auto', 'auto']}
                            tick={{ fontSize: 10, fill: '#9ca3af' }}
                            width={35}
                            axisLine={false}
                            tickLine={false}
                            orientation="right"
                        />
                        <Tooltip content={<CustomTooltip />} />
                        <Legend wrapperStyle={{ fontSize: 10 }} iconType="circle" />

                        {lines.map((line, i) => (
                            <Line
                                key={i}
                                type="monotone"
                                dataKey={line.key}
                                name={line.name}
                                stroke={line.color}
                                strokeWidth={2}
                                dot={false}
                                isAnimationActive={false}
                            />
                        ))}
                    </LineChart>
                </ResponsiveContainer>
            </div>
        </div>
    );
};

export default function TimeSeriesCharts({ buffer }) {
    return (
        <motion.div
            initial={{ opacity: 0, scale: 0.95 }}
            animate={{ opacity: 1, scale: 1 }}
            className="glass-panel p-5 rounded-2xl flex flex-col gap-4 h-full overflow-y-auto"
            style={{ scrollbarWidth: 'none' }}
        >
            <div className="flex items-center justify-between mb-2">
                <h2 className="text-xl font-bold text-gray-800">Telemetry Data</h2>
            </div>

            <div className="flex flex-col gap-4">
                <ChartSection
                    title="IMU Accelerometer (mg)"
                    data={buffer.imu}
                    lines={[
                        { key: 'ax', name: 'X-Axis', color: '#FF6B00' },
                        { key: 'ay', name: 'Y-Axis', color: '#3b82f6' },
                        { key: 'az', name: 'Z-Axis', color: '#10b981' }
                    ]}
                />

                <ChartSection
                    title="Health Vitals"
                    data={buffer.health}
                    lines={[
                        { key: 'bpm', name: 'Heart Rate', color: '#ef4444' },
                        { key: 'spo2', name: 'SpO2 (%)', color: '#8b5cf6' }
                    ]}
                />

                <ChartSection
                    title="Environmental"
                    data={buffer.environment}
                    lines={[
                        { key: 'ch4', name: 'CH4 ppm', color: '#f59e0b' },
                        { key: 'battery', name: 'Battery (V)', color: '#64748b' }
                    ]}
                />
            </div>
        </motion.div>
    );
}
