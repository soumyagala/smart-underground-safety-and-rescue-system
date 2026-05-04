import { useRef, useMemo } from 'react';
import { Canvas, useFrame } from '@react-three/fiber';
import { OrbitControls, Sphere, Html, Line } from '@react-three/drei';
import * as THREE from 'three';
import { motion } from 'framer-motion';

const IMUModel = ({ ax, ay, az, magnitude }) => {
    const group = useRef();
    const sphereRef = useRef();

    // Calculate rotation from ax, ay, az (low pass filter logic)
    const targetRotation = useMemo(() => new THREE.Euler(), []);

    if (ax !== undefined && ay !== undefined && az !== undefined) {
        const roll = Math.atan2(ay, az);
        const pitch = Math.atan2(-ax, Math.sqrt(ay * ay + az * az));
        targetRotation.set(pitch, 0, roll);
    }

    useFrame(() => {
        if (group.current) {
            // Smooth interpolation for rotation
            group.current.rotation.x += (targetRotation.x - group.current.rotation.x) * 0.1;
            group.current.rotation.z += (targetRotation.z - group.current.rotation.z) * 0.1;

            // Idle float
            if (magnitude < 0.2) {
                group.current.position.y = Math.sin(Date.now() / 1000) * 0.1;
            } else {
                group.current.position.y = 0;
            }
        }
    });

    const glowIntensity = Math.min(magnitude || 1, 3);
    const color = new THREE.Color('#FF6B00');

    return (
        <group ref={group}>
            {/* Base White Sphere */}
            <Sphere args={[2, 32, 32]}>
                <meshStandardMaterial
                    color="#ffffff"
                    roughness={0.2}
                    metalness={0.1}
                    transparent
                    opacity={0.9}
                />
            </Sphere>

            {/* Wireframe Overlay */}
            <Sphere args={[2.02, 16, 16]}>
                <meshBasicMaterial
                    color={color}
                    wireframe={true}
                    transparent
                    opacity={glowIntensity * 0.3}
                />
            </Sphere>

            {/* Dynamic Glow */}
            <pointLight
                position={[0, 0, 0]}
                color={color}
                intensity={glowIntensity * 5}
                distance={5}
            />

            {/* Axis Lines */}
            <Line points={[[0, 0, 0], [3, 0, 0]]} color="red" lineWidth={2} />
            <Line points={[[0, 0, 0], [0, 3, 0]]} color="green" lineWidth={2} />
            <Line points={[[0, 0, 0], [0, 0, 3]]} color="blue" lineWidth={2} />
        </group>
    );
};

export default function IMUSphere({ data }) {
    const ax = data?.ax || 0;
    const ay = data?.ay || 0;
    const az = data?.az || 1000;
    const mag = data?.vectorMagnitude || 1;

    const roll = (Math.atan2(ay, az) * (180 / Math.PI)).toFixed(1);
    const pitch = (Math.atan2(-ax, Math.sqrt(ay * ay + az * az)) * (180 / Math.PI)).toFixed(1);

    return (
        <motion.div
            initial={{ opacity: 0, scale: 0.9 }}
            animate={{ opacity: 1, scale: 1 }}
            className="glass-panel p-0 rounded-2xl flex flex-col h-[500px] overflow-hidden relative border border-primary/20 bg-gradient-to-b from-gray-900 to-gray-800"
        >
            {/* Overlay data metrics */}
            <div className="absolute top-4 left-4 z-10 bg-black/40 p-3 rounded-lg backdrop-blur-md text-white border border-white/10 shadow-xl">
                <h3 className="text-xs font-bold text-gray-400 mb-2 uppercase tracking-wider">Spatial Orientation</h3>
                <div className="grid grid-cols-2 gap-x-4 gap-y-1 text-sm font-mono">
                    <span className="text-gray-300">Roll:</span> <span className="text-primary font-bold">{roll}°</span>
                    <span className="text-gray-300">Pitch:</span> <span className="text-primary font-bold">{pitch}°</span>
                    <span className="text-gray-300">Force:</span> <span className="text-primary font-bold">{mag}g</span>
                </div>
            </div>

            <div className="absolute top-4 right-4 z-10 flex flex-col gap-1 items-end">
                <span className="text-[10px] bg-red-500/20 text-red-400 px-2 py-1 rounded font-mono">X: {ax} mg</span>
                <span className="text-[10px] bg-green-500/20 text-green-400 px-2 py-1 rounded font-mono">Y: {ay} mg</span>
                <span className="text-[10px] bg-blue-500/20 text-blue-400 px-2 py-1 rounded font-mono">Z: {az} mg</span>
            </div>

            <Canvas camera={{ position: [5, 5, 5], fov: 50 }} className="flex-1 w-full h-full">
                {/* Environment setup */}
                <ambientLight intensity={0.5} />
                <directionalLight position={[10, 10, 5]} intensity={1.5} color="#ffffff" />

                <IMUModel ax={ax} ay={ay} az={az} magnitude={mag} />

                <OrbitControls
                    enableZoom={true}
                    enablePan={false}
                    autoRotate={mag < 0.2}
                    autoRotateSpeed={0.5}
                />
            </Canvas>
        </motion.div>
    );
}
