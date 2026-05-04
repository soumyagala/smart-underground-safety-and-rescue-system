import { parsePacket } from './parsePacket';

class SerialReader {
    constructor() {
        this.port = null;
        this.reader = null;
        this.keepReading = true;
        this.onDataCallback = null;
        this.onDisconnectCallback = null;
    }

    async connect(onData, onDisconnect) {
        if (!('serial' in navigator)) {
            throw new Error('Web Serial API not supported in this browser.');
        }

        try {
            this.port = await navigator.serial.requestPort();
            await this.port.open({ baudRate: 115200 });
            this.keepReading = true;
            this.onDataCallback = onData;
            this.onDisconnectCallback = onDisconnect;

            this.readLoop();
            return true;
        } catch (error) {
            console.error('Serial connection failed:', error);
            throw error;
        }
    }

    async readLoop() {
        while (this.port.readable && this.keepReading) {
            const textDecoder = new TextDecoderStream();
            this.readableStreamClosed = this.port.readable.pipeTo(textDecoder.writable);
            this.reader = textDecoder.readable.getReader();

            let buffer = '';

            try {
                while (true) {
                    const { value, done } = await this.reader.read();
                    if (done) break;

                    buffer += value;
                    const lines = buffer.split('\n');

                    // Keep the last partial line in the buffer
                    buffer = lines.pop();

                    for (const line of lines) {
                        const trimmedLine = line.trim();
                        if (trimmedLine.length > 0) {
                            const parsedData = parsePacket(trimmedLine);
                            if (parsedData && this.onDataCallback) {
                                this.onDataCallback(parsedData, trimmedLine);
                            }
                        }
                    }
                }
            } catch (error) {
                console.error('Read loop error:', error);
            } finally {
                this.reader.releaseLock();
            }
        }
    }

    async sendCommand(value) {
        if (!this.port || !this.port.writable) {
            throw new Error('Serial port not connected or not writable.');
        }
        // Validate range
        const num = parseInt(value, 10);
        if (isNaN(num) || num < 0 || num > 5) {
            throw new Error(`Invalid command value: ${value}. Must be 0–5.`);
        }
        // Get a temporary writer — releases immediately after to not block the read loop
        const writer = this.port.writable.getWriter();
        try {
            const encoded = new TextEncoder().encode(`${num}\n`);
            await writer.write(encoded);
            console.log(`[Serial] Sent command: ${num}`);
        } finally {
            writer.releaseLock();
        }
    }

    async disconnect() {
        this.keepReading = false;
        if (this.reader) {
            await this.reader.cancel();
        }
        if (this.readableStreamClosed) {
            await this.readableStreamClosed.catch(() => { /* Ignore the error */ });
        }
        if (this.port) {
            await this.port.close();
            this.port = null;
        }
        if (this.onDisconnectCallback) {
            this.onDisconnectCallback();
        }
    }
}

export const serialManager = new SerialReader();
