import { useState, useRef } from 'react';

const STATUS = {
    idle: { text: 'Ready', color: '#888' },
    sent: { text: 'Command Sent ✓', color: '#22c55e' },
    invalid: { text: 'Invalid Input (0–5 only)', color: '#ef4444' },
    error: { text: 'Serial Not Connected', color: '#ef4444' },
    writing: { text: 'Sending…', color: '#ff6600' },
};

export default function SerialCommandConsole({ isConnected, onSendCommand }) {
    const [inputVal, setInputVal] = useState('');
    const [status, setStatus] = useState('idle');
    const [lastCmd, setLastCmd] = useState(null);
    const [history, setHistory] = useState([]);
    const [disabled, setDisabled] = useState(false);
    const timerRef = useRef(null);

    const validate = (v) => {
        const n = parseInt(v, 10);
        return !isNaN(n) && n >= 0 && n <= 5 && String(n) === v.trim();
    };

    const handleSend = async () => {
        const trimmed = inputVal.trim();

        if (!isConnected) { setStatus('error'); return; }
        if (!validate(trimmed)) { setStatus('invalid'); return; }

        const num = parseInt(trimmed, 10);

        // Debounce — disable for 300ms
        setDisabled(true);
        setStatus('writing');
        clearTimeout(timerRef.current);

        try {
            await onSendCommand(num);
            setStatus('sent');
            setLastCmd(num);
            const ts = new Date().toLocaleTimeString();
            setHistory(prev => [{ cmd: num, ts }, ...prev].slice(0, 10));
        } catch (e) {
            setStatus('error');
            console.error('[SerialConsole] Send failed:', e);
        }

        timerRef.current = setTimeout(() => {
            setDisabled(false);
            setStatus('idle');
        }, 300);
    };

    const handleKeyDown = (e) => { if (e.key === 'Enter') handleSend(); };

    const st = STATUS[status];
    const isValid = validate(inputVal.trim());

    return (
        <div style={{
            background: '#fff',
            border: '1.5px solid #ffe0cc',
            borderRadius: 12,
            padding: '16px 20px',
            marginTop: 16,
            fontFamily: 'monospace',
            boxShadow: '0 2px 12px rgba(255,102,0,0.08)',
        }}>
            {/* Header */}
            <div style={{ display: 'flex', alignItems: 'center', gap: 8, marginBottom: 12 }}>
                <span style={{ fontSize: 18 }}>📡</span>
                <span style={{ fontWeight: 700, fontSize: 14, color: '#ff6600', letterSpacing: 1 }}>
                    SERIAL COMMAND CONSOLE
                </span>
                <span style={{
                    marginLeft: 'auto', fontSize: 11, padding: '2px 8px',
                    borderRadius: 20,
                    background: isConnected ? '#dcfce7' : '#fee2e2',
                    color: isConnected ? '#16a34a' : '#dc2626',
                    fontWeight: 600,
                }}>
                    {isConnected ? '● CONNECTED' : '○ DISCONNECTED'}
                </span>
            </div>

            {/* Description */}
            <div style={{ fontSize: 12, color: '#888', marginBottom: 12 }}>
                Send a command (0–5) to the ESP32. Values are forwarded over serial.
            </div>

            {/* Input Row */}
            <div style={{ display: 'flex', gap: 10, alignItems: 'center' }}>
                {/* Dropdowns for quick selection */}
                <select
                    value={inputVal}
                    onChange={e => { setInputVal(e.target.value); setStatus('idle'); }}
                    style={{
                        border: '1.5px solid', borderColor: isValid ? '#ff6600' : '#ddd',
                        borderRadius: 8, padding: '8px 12px', fontSize: 14,
                        background: '#fafafa', color: '#222', cursor: 'pointer',
                        outline: 'none', flex: '0 0 80px',
                    }}
                >
                    <option value="">–</option>
                    {[0, 1, 2, 3, 4, 5].map(n => (
                        <option key={n} value={String(n)}>{n}</option>
                    ))}
                </select>

                {/* Free-text input */}
                <input
                    type="number"
                    min={0} max={5}
                    value={inputVal}
                    placeholder="0–5"
                    onChange={e => { setInputVal(e.target.value); setStatus('idle'); }}
                    onKeyDown={handleKeyDown}
                    disabled={disabled}
                    style={{
                        flex: 1,
                        border: '1.5px solid', borderColor: isValid ? '#ff6600' : '#ddd',
                        borderRadius: 8, padding: '8px 12px', fontSize: 15,
                        background: '#fafafa', color: '#222', outline: 'none',
                        fontFamily: 'monospace',
                    }}
                />

                {/* Send button */}
                <button
                    onClick={handleSend}
                    disabled={disabled || !isValid || !isConnected}
                    style={{
                        background: (disabled || !isValid || !isConnected) ? '#ddd' : '#ff6600',
                        color: '#fff', border: 'none', borderRadius: 8,
                        padding: '9px 22px', fontSize: 14, fontWeight: 700,
                        cursor: (disabled || !isValid || !isConnected) ? 'not-allowed' : 'pointer',
                        transition: 'background 0.2s',
                        letterSpacing: 0.5,
                    }}
                >
                    {status === 'writing' ? '…' : 'Send'}
                </button>
            </div>

            {/* Status bar */}
            <div style={{ marginTop: 10, fontSize: 12, color: st.color, fontWeight: 600, minHeight: 18 }}>
                {st.text}
                {lastCmd !== null && status === 'sent' && (
                    <span style={{ marginLeft: 8, color: '#888', fontWeight: 400 }}>
                        → cmd={lastCmd}
                    </span>
                )}
            </div>

            {/* Command History */}
            {history.length > 0 && (
                <details style={{ marginTop: 10 }}>
                    <summary style={{ fontSize: 11, color: '#aaa', cursor: 'pointer', userSelect: 'none' }}>
                        History ({history.length})
                    </summary>
                    <div style={{
                        marginTop: 6, maxHeight: 120, overflowY: 'auto',
                        fontSize: 11, color: '#555',
                        borderTop: '1px solid #eee', paddingTop: 6,
                    }}>
                        {history.map((h, i) => (
                            <div key={i} style={{ padding: '2px 0' }}>
                                <span style={{ color: '#ff6600', fontWeight: 700 }}>{h.cmd}</span>
                                <span style={{ color: '#bbb', marginLeft: 8 }}>{h.ts}</span>
                            </div>
                        ))}
                    </div>
                </details>
            )}
        </div>
    );
}
