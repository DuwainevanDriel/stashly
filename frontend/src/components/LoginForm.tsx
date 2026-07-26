import { useState, type FormEvent } from 'react';
import { COLORS, FONT_SANS, MAX_WIDTH } from '../lib/tokens';
import { login, ApiError } from '../lib/api';
import { setToken } from '../lib/auth';

export default function LoginForm() {
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');
  const [error, setError] = useState('');
  const [submitting, setSubmitting] = useState(false);

  const handleSubmit = async (e: FormEvent<HTMLFormElement>) => {
    e.preventDefault();
    setError('');
    setSubmitting(true);
    try {
      const res = await login(email, password);
      setToken(res.accessToken);
      window.location.href = '/app';
    } catch (err) {
      setError(err instanceof ApiError ? err.message : 'Login failed.');
    } finally {
      setSubmitting(false);
    }
  };

  return (
    <div style={{ minHeight: '100vh', background: COLORS.pageBg, display: 'flex', justifyContent: 'center', fontFamily: FONT_SANS, color: COLORS.ink }}>
      <div style={{ width: '100%', maxWidth: MAX_WIDTH, background: COLORS.cardBg, minHeight: '100vh', padding: '48px 24px', display: 'flex', flexDirection: 'column', gap: 24 }}>
        <div>
          <div style={{ fontSize: 15, fontWeight: 800, letterSpacing: '0.08em', textTransform: 'uppercase' }}>Ledger</div>
          <div style={{ fontSize: 22, fontWeight: 700, marginTop: 12 }}>Log in</div>
        </div>
        <form onSubmit={handleSubmit} style={{ display: 'flex', flexDirection: 'column', gap: 16 }}>
          <div style={{ display: 'flex', flexDirection: 'column', gap: 6 }}>
            <label style={{ fontSize: 12, fontWeight: 600, color: COLORS.mutedStrong }}>Email</label>
            <input
              type="email" required value={email} onChange={(e) => setEmail(e.target.value)}
              style={{ border: `1px solid ${COLORS.borderStrong}`, borderRadius: 12, padding: '11px 14px', fontSize: 16, background: COLORS.white }}
            />
          </div>
          <div style={{ display: 'flex', flexDirection: 'column', gap: 6 }}>
            <label style={{ fontSize: 12, fontWeight: 600, color: COLORS.mutedStrong }}>Password</label>
            <input
              type="password" required value={password} onChange={(e) => setPassword(e.target.value)}
              style={{ border: `1px solid ${COLORS.borderStrong}`, borderRadius: 12, padding: '11px 14px', fontSize: 16, background: COLORS.white }}
            />
          </div>
          {error && <div style={{ fontSize: 12.5, color: COLORS.danger, fontWeight: 600 }}>{error}</div>}
          <button
            type="submit" disabled={submitting}
            style={{ border: 'none', background: COLORS.ink, color: COLORS.cardBg, borderRadius: 14, padding: '15px 0', fontSize: 15, fontWeight: 700, cursor: 'pointer' }}
          >
            {submitting ? 'Logging in…' : 'Log in'}
          </button>
        </form>
        <div style={{ fontSize: 13, color: COLORS.muted }}>
          No account? <a href="/register" style={{ color: COLORS.ink, fontWeight: 600 }}>Register</a>
        </div>
      </div>
    </div>
  );
}
