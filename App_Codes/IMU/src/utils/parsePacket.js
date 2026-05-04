export function parsePacket(line) {
    try {
        // Expected format: [MAC_ADDRESS]: [val1 val2 ... val12]
        // Or just: [val1 val2 ... val12]

        let dataString = line;

        // Strip MAC part — find last occurrence of ]: and take everything after
        if (line.includes(']:')) {
            const idx = line.lastIndexOf(']:');
            dataString = line.substring(idx + 2).trim();
        }

        // Now extract the content of the FIRST (and only remaining) bracket set
        const match = dataString.match(/\[([^\]]+)\]/);
        if (!match) {
            console.warn('[parsePacket] No bracket match found in:', dataString);
            return null;
        }

        const valuesStr = match[1].trim();
        const values = valuesStr.split(/\s+/).map(Number);

        if (values.length !== 12 || values.some(isNaN)) {
            console.warn(`[parsePacket] Rejected: expected 12 values, got ${values.length}. Raw: "${valuesStr}"`);
            return null; // Invalid packet
        }

        return {
            timestamp: Date.now(),
            ax: values[0],
            ay: values[1],
            az: values[2],
            ch4: values[3],
            battery: values[4],
            fsrRaw: values[5],
            currentState: values[6],
            sosLatched: values[7],
            manualOverrideActive: values[8],
            bpm: values[9],
            spo2: values[10],
            vectorMagnitude: values[11],
        };
    } catch (error) {
        console.error('Error parsing packet:', error);
        return null;
    }
}
