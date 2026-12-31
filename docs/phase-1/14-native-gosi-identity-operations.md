# Native GOSI identity — first administrator and browser sessions

## First administrator bootstrap

1. Configure a strong temporary `Bootstrap__Token` in the API application's Coolify runtime environment.
2. Apply database migrations using the controlled release command.
3. Open `https://gcss.momken.com/setup` and enter the temporary token plus the initial administrator's account details.
4. The API creates the first local GOSI user, the `SystemAdministrator` role, and its initial permissions in one serializable transaction.
5. The endpoint refuses bootstrap once any user exists or the bootstrap audit event is present.
6. Remove `Bootstrap__Token` from Coolify immediately after successful bootstrap.
7. Sign in through `/login`. All subsequent users must be provisioned by GOSI administrators.

The setup form does not store the bootstrap token or password in browser storage. It posts to the same-origin API proxy and receives HttpOnly cookies.

## Browser session security

- Access and refresh cookies are HttpOnly, Secure in production and SameSite=Strict.
- Both cookies use the application root path so the server-side API proxy can renew sessions on any protected API route.
- Browser mutations are rejected when Origin does not match the fixed `APP_ORIGIN` deployment setting or Fetch Metadata indicates a cross-site request. Set `APP_ORIGIN=https://gcss.momken.com` on the web application; do not rely on an internal container host or forwarded Host header.
- The refresh secret is rotated on every refresh; the web proxy forwards the new cookies and retries the original API request once.
- The catch-all auth proxy permits only the fixed GOSI auth endpoints and methods.
- No tokens are stored in localStorage or sessionStorage.
- Next.js proxy guards application pages; API authorization remains enforced independently by the .NET API.

## Operational requirements

- Keep API and database network access private except for the HTTPS API hostname.
- Never enable public PostgreSQL access.
- Configure `PLATFORM_API_BASE_URL=https://api.gcss.momken.com` on the web application.
- Configure a unique local signing key and database credentials in Coolify's secret-safe environment editor.
