import type { AssetStatus, AssetType } from "../constants/assets";

export interface Asset {
  id: number;
  name: string;
  assetTag: string;
  type: AssetType;
  brand?: string;
  model?: string;
  serialNumber?: string;
  location?: string;
  status: AssetStatus;
  purchaseDate?: string;
}

export interface CreateAsset {
  name: string;
  assetTag: string;
  type: AssetType;
  brand?: string;
  model?: string;
  serialNumber?: string;
  location?: string;
  status: AssetStatus;
  purchaseDate?: string;
}
