import { useEffect, useState } from "react";
import { getAssets, createAsset } from "../api/assets";
import AssetTable from "../components/AssetTable";
import AssetForm from "../components/AssetForm";
import type { Asset, CreateAsset } from "../types/Asset";

function AssetsPage() {
  const [assets, setAssets] = useState<Asset[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState<string | null>(null);

  useEffect(() => {
    async function loadAssets() {
      try {
        const data = await getAssets();
        setAssets(data);
      } catch (error) {
        console.error("Failed to load assets:", error);
        setError("Failed to load assets.");
      } finally {
        setLoading(false);
      }
    }

    loadAssets();
  }, []);

  async function handleCreateAsset(newAsset: CreateAsset) {
    try {
      const createdAsset = await createAsset(newAsset);

      setAssets((currentAssets) => [...currentAssets, createdAsset]);
    } catch (error) {
      console.error("Failed to create asset:", error);
      setError("Failed to create asset.");
    }
  }

  if (loading) {
    return <p>Loading assets...</p>;
  }

  if (error) {
    return <p>{error}</p>;
  }

  return (
    <main>
      <h1>Assets</h1>

      <AssetForm onSubmit={handleCreateAsset} />

      <AssetTable assets={assets} />
    </main>
  );
}

export default AssetsPage;
