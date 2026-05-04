export class DataBuffer {
    constructor(maxSize = 200) {
        this.maxSize = maxSize;
        this.buffer = {
            imu: [],
            environment: [],
            health: [],
            system: []
        };
    }

    push(data) {
        const timestamp = data.timestamp;

        const imuPoint = { time: timestamp, ax: data.ax, ay: data.ay, az: data.az };
        const envPoint = { time: timestamp, ch4: data.ch4, battery: data.battery };
        const healthPoint = { time: timestamp, bpm: data.bpm, spo2: data.spo2 };
        const sysPoint = { time: timestamp, fsrRaw: data.fsrRaw, sosLatched: data.sosLatched, manualOverrideActive: data.manualOverrideActive };

        this.buffer.imu.push(imuPoint);
        this.buffer.environment.push(envPoint);
        this.buffer.health.push(healthPoint);
        this.buffer.system.push(sysPoint);

        if (this.buffer.imu.length > this.maxSize) {
            this.buffer.imu.shift();
            this.buffer.environment.shift();
            this.buffer.health.shift();
            this.buffer.system.shift();
        }
    }

    get data() {
        return this.buffer;
    }

    clear() {
        this.buffer = {
            imu: [],
            environment: [],
            health: [],
            system: []
        };
    }
}
