import { useEffect, useState } from "react";
import { getAssets, createAsset } from "../api/assets";
import { ApiError } from "../api/ApiError";
import AssetTable from "../components/AssetTable";
import AssetForm from "../components/AssetForm";
import type { Asset, CreateAsset } from "../types/Asset";

function AssetsPage() {
  const [assets, setAssets] = useState<Asset[]>([]);
  const [loading, setLoading] = useState(true);
  const [loadError, setLoadError] = useState<string | null>(null);
  const [createError, setCreateError] = useState<string | null>(null);

  useEffect(() => {
    async function loadAssets() {
      try {
        const data = await getAssets();
        setAssets(data);
      } catch (error) {
        console.error("Failed to load assets:", error);
        setLoadError("Failed to load assets.");
      } finally {
        setLoading(false);
      }
    }

    loadAssets();
  }, []);

  async function handleCreateAsset(newAsset: CreateAsset) {
    setCreateError(null);

    try {
      const createdAsset = await createAsset(newAsset);

      setAssets((currentAssets) => [...currentAssets, createdAsset]);
    } catch (error) {
      console.error("Failed to create asset:", error);

      if (error instanceof ApiError) {
        setCreateError(error.message);
      } else {
        setCreateError("An unexpected error occurred.");
      }

      throw error;
    }
  }

  if (loading) {
    return <p>Loading assets...</p>;
  }

  if (loadError) {
    return <p>{loadError}</p>;
  }

  return (
    <main>
      <h1>Assets</h1>

      <AssetForm onSubmit={handleCreateAsset} error={createError} />

      <AssetTable assets={assets} />
    </main>
  );
}

export default AssetsPage;
