import type { Asset, CreateAsset } from "../types/Asset";
import { handleApiResponse } from "./request";

const API_URL = `${import.meta.env.VITE_API_URL}/api/assets`;

export async function getAssets(): Promise<Asset[]> {
  const response = await fetch(API_URL);

  return handleApiResponse<Asset[]>(response);
}

export async function createAsset(asset: CreateAsset): Promise<Asset> {
  const response = await fetch(API_URL, {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
    },
    body: JSON.stringify(asset),
  });

  return handleApiResponse<Asset>(response);
}
