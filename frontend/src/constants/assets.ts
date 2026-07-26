export const ASSET_TYPES = [
  "Laptop",
  "Desktop",
  "Printer",
  "PosTerminal",
  "NetworkDevice",
  "Other",
] as const;

export const ASSET_STATUSES = [
  "Active",
  "InRepair",
  "Retired",
  "Lost",
] as const;

export type AssetType = (typeof ASSET_TYPES)[number];
export type AssetStatus = (typeof ASSET_STATUSES)[number];
