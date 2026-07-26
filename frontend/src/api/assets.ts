import type { Asset, CreateAsset } from "../types/Asset";

const API_URL = `${import.meta.env.VITE_API_URL}/api/assets`;

export async function getAssets(): Promise<Asset[]> {
  const response = await fetch(API_URL);

  if (!response.ok) {
    throw new Error(`Failed to fetch assets: ${response.status}`);
  }

  return response.json();
}

export async function createAsset(asset: CreateAsset): Promise<Asset> {
  const response = await fetch(API_URL, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify(asset),
  });

  if (!response.ok) {
    throw new Error(`Failed to create asset: ${response.status}`);
  }

  return response.json();
}
