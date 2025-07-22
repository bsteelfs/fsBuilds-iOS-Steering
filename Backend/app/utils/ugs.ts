const axios = require('axios');
const jwt = require('jsonwebtoken');
const jwktopem = require('jwk-to-pem');

// Module-level cache variables
let cachedJWKS = null;
let lastFetchTime: number = 0;
const CACHE_DURATION: number = 4 * 60 * 60 * 1000; // 24 hours in milliseconds
const UNITY_JWKS_URL: string = 'https://api.prd.identity.corp.unity3d.com/.well-known/jwks.json';
const UNITY_AUTH_URL: string = `https://services.api.unity.com/auth/v1/token-exchange?projectId=${process.env.UGS_PROJECT_ID}&environmentId=${process.env.UGS_ENV_ID}`;
const UNITY_SCRIPT_URL: string = `https://cloud-code.services.api.unity.com/v1/projects/${process.env.UGS_PROJECT_ID}/scripts/VirtualPurchase`;

export async function tokenExchange() {
  const res = await axios.post(UNITY_AUTH_URL,
    {},
    {
      headers: {
        'Authorization': `Basic ${process.env.UGS_SERVICE_ACCOUNT_SECRET}`
      }
    }
  )

  return res.data;
}

export async function virtualPurchase(accessToken, playerId, productId) {
  const res = await axios.post(UNITY_SCRIPT_URL,
    { params: { playerId, productId } },
    { headers: { 'Authorization': `Bearer ${accessToken}`} }
  );

  return res.data;
}

async function fetchJWKS() {
  try {
    const response = await axios.get(UNITY_JWKS_URL);
    cachedJWKS = response.data;
    lastFetchTime = Date.now();

    return cachedJWKS;
  } catch (error) {
    throw new Error('Failed to fetch JWKS from Unity identity service');
  }
}

export async function validateUnityToken(token: string) {
  let decodedToken = jwt.decode(token, { complete: true });

  let kid = decodedToken.header.kid;
  const jwks = await getJWKS();

  const key = jwks.keys.find((k) => k.kid === kid);
  const publicKey = jwktopem(key);

  const payload = jwt.verify(token, publicKey);

  return payload.sub
}

async function getJWKS() {
  const now = Date.now();

  // If we have cached JWKS and it's not expired, use it
  if (cachedJWKS && (now - lastFetchTime) < CACHE_DURATION) {
    return cachedJWKS;
  }

  // Otherwise, fetch fresh JWKS
  return await fetchJWKS();
}