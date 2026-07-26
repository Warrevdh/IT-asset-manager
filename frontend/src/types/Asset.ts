export interface Asset {
  id: number;
  name: string;
  assetTag: string;
  type: string;
  brand?: string;
  model?: string;
  serialNumber?: string;
  location?: string;
  status: string;
  purchaseDate?: string;
}

export interface CreateAsset {
  name: string;
  assetTag: string;
  type: string;
  brand?: string;
  model?: string;
  serialNumber?: string;
  location?: string;
  status: string;
  purchaseDate?: string;
}
