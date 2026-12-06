import { readFile, writeFile } from 'node:fs/promises';
import { dirname, resolve } from 'node:path';
import { fileURLToPath } from 'node:url';

const frontendDirectory = resolve(dirname(fileURLToPath(import.meta.url)), '..');
const envPath = resolve(frontendDirectory, '.env');
const outputPath = resolve(frontendDirectory, 'public', 'runtime-config.js');

let envContents;
try {
  envContents = await readFile(envPath, 'utf8');
} catch (error) {
  if (error.code === 'ENOENT') {
    throw new Error('Missing frontend/.env. Copy .env.example to .env and set NG_APP_API_URL.');
  }
  throw error;
}

const apiUrlLine = envContents
  .split(/\r?\n/)
  .find((line) => /^\s*NG_APP_API_URL\s*=/.test(line));

if (!apiUrlLine) {
  throw new Error('frontend/.env must define NG_APP_API_URL.');
}

const apiUrlValue = apiUrlLine.slice(apiUrlLine.indexOf('=') + 1).trim();
const apiUrl = apiUrlValue.replace(/^(['"])(.*)\1$/, '$2').replace(/\/+$/, '');

if (!apiUrl) {
  throw new Error('NG_APP_API_URL cannot be empty.');
}

if (apiUrl.startsWith('/')) {
  if (apiUrl.startsWith('//') || apiUrl.includes('?') || apiUrl.includes('#')) {
    throw new Error('A relative NG_APP_API_URL must be a root-relative path without query or hash.');
  }
} else {
  let parsedApiUrl;
  try {
    parsedApiUrl = new URL(apiUrl);
  } catch {
    throw new Error('NG_APP_API_URL must be an absolute HTTP(S) URL or a root-relative path.');
  }

  if (parsedApiUrl.protocol !== 'http:' && parsedApiUrl.protocol !== 'https:') {
    throw new Error('NG_APP_API_URL must use HTTP or HTTPS.');
  }
}

const runtimeConfig = `window.__YORFIT_CONFIG__ = ${JSON.stringify({ apiUrl })};\n`;
await writeFile(outputPath, runtimeConfig, 'utf8');
