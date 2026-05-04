import { Heart, Activity, Battery, AlertTriangle, ShieldAlert, Wind, HardHat } from 'lucide-react';
import { motion } from 'framer-motion';

const StatusCard = ({ title, value, unit, icon: Icon, alert, danger }) => {
    return (
        <motion.div
            whileHover={{ scale: 1.03 }}
            className={`relative overflow-hidden p-5 rounded-2xl glass-panel flex flex-col justify-between 
        ${danger ? 'border-red-500 glow-red bg-red-50/10' : alert ? 'border-orange-500 glow-orange' : 'border-white/20'}`}
        >
            <div className="flex justify-between items-start mb-2">
                <h3 className="text-gray-500 font-medium text-sm tracking-wide">{title}</h3>
                <div className={`p-2 rounded-lg ${danger ? 'bg-red-500/20 text-red-500' : 'bg-primary/10 text-primary'}`}>
                    <Icon size={20} />
                </div>
            </div>

            <div className="flex items-baseline gap-1 mt-2">
                <span className={`text-3xl font-bold tracking-tight ${danger ? 'text-red-500' : 'text-gray-800'}`}>
                    {value !== undefined ? value : '--'}
                </span>
                <span className="text-gray-500 text-sm font-medium">{unit}</span>
            </div>

            {/* Background Decorative Element */}
            <div className="absolute -bottom-6 -right-6 opacity-5 pointer-events-none">
                <Icon size={100} />
            </div>
        </motion.div>
    );
};

export default function StatusCards({ data }) {
    const isSOS = data?.sosLatched === 1;
    const isCh4High = data?.ch4 > 2.0;
    const isSpo2Low = data?.spo2 < 90 && data?.spo2 > 0;
    const helmetAlert = data?.currentState === 0;

    return (
        <div className="grid grid-cols-2 lg:grid-cols-6 gap-4">
            <StatusCard
                title="Heart Rate"
                value={data?.bpm}
                unit="BPM"
                icon={Heart}
            />
            <StatusCard
                title="SpO₂"
                value={data?.spo2}
                unit="%"
                icon={Activity}
                danger={isSpo2Low}
            />
            <StatusCard
                title="Battery"
                value={data?.battery}
                unit="V"
                icon={Battery}
                alert={data?.battery < 7.0}
            />
            <StatusCard
                title="SOS Status"
                value={isSOS ? 'ACTIVE' : 'SAFE'}
                unit=""
                icon={AlertTriangle}
                danger={isSOS}
            />
            <StatusCard
                title="Helmet State"
                value={helmetAlert ? 'OFF' : 'ON'}
                unit=""
                icon={HardHat}
                alert={helmetAlert}
            />
            <StatusCard
                title="CH4 Level"
                value={data?.ch4}
                unit="ppm"
                icon={Wind}
                danger={isCh4High}
            />
        </div>
    );
}
