export function generateRandomData() {
    const ax = Math.floor(Math.random() * 400 - 200); // -200 to 200
    const ay = Math.floor(Math.random() * 400 - 200);
    const az = Math.floor(Math.random() * 200 + 850); // around 1g (1000mg)

    const ch4 = (Math.random() * 0.5 + 1.5).toFixed(2);
    const battery = (Math.random() * 0.2 + 7.4).toFixed(2);
    const fsrRaw = Math.floor(Math.random() * 500 + 3500); // 3500 - 4000

    const currentState = Math.random() > 0.05 ? 1 : 0;
    const sosLatched = Math.random() > 0.98 ? 1 : 0;
    const manualOverrideActive = Math.random() > 0.95 ? 1 : 0;

    const bpm = Math.floor(Math.random() * 30 + 60); // 60 to 90
    const spo2 = (Math.random() * 5 + 94).toFixed(2); // 94 to 99

    const vectorMagnitude = Math.sqrt(Math.pow(ax / 1000, 2) + Math.pow(ay / 1000, 2) + Math.pow(az / 1000, 2)).toFixed(2);

    return {
        timestamp: Date.now(),
        ax: Number(ax),
        ay: Number(ay),
        az: Number(az),
        ch4: Number(ch4),
        battery: Number(battery),
        fsrRaw: Number(fsrRaw),
        currentState: Number(currentState),
        sosLatched: Number(sosLatched),
        manualOverrideActive: Number(manualOverrideActive),
        bpm: Number(bpm),
        spo2: Number(spo2),
        vectorMagnitude: Number(vectorMagnitude),
    };
}

export function generateRawLine(data) {
    // [A0:85:E3:F1:87:3C]: [129 -31 1024 1.85 7.60 4095 1 0 0 78 91.50 1.31]
    return `[Mock:MAC:Address]: [${data.ax} ${data.ay} ${data.az} ${data.ch4} ${data.battery} ${data.fsrRaw} ${data.currentState} ${data.sosLatched} ${data.manualOverrideActive} ${data.bpm} ${data.spo2} ${data.vectorMagnitude}]`;
}
