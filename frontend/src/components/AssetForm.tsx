import { useState } from "react";
import type { CreateAsset } from "../types/Asset";
import type { SubmitEvent } from "react";
import {
  ASSET_STATUSES,
  ASSET_TYPES,
  type AssetStatus,
  type AssetType,
} from "../constants/assets";

interface AssetFormProps {
  onSubmit: (asset: CreateAsset) => Promise<void>;
  error?: string | null;
}

function AssetForm({ onSubmit, error }: AssetFormProps) {
  const [name, setName] = useState("");
  const [assetTag, setAssetTag] = useState("");
  const [type, setType] = useState<AssetType>("Laptop");
  const [brand, setBrand] = useState("");
  const [model, setModel] = useState("");
  const [serialNumber, setSerialNumber] = useState("");
  const [location, setLocation] = useState("");
  const [status, setStatus] = useState<AssetStatus>("Active");
  const [purchaseDate, setPurchaseDate] = useState("");
  const [submitting, setSubmitting] = useState(false);

  async function handleSubmit(event: SubmitEvent<HTMLFormElement>) {
    event.preventDefault();

    try {
      setSubmitting(true);

      if (!name.trim() || !assetTag.trim()) {
        return;
      }

      await onSubmit({
        name: name.trim(),
        assetTag: assetTag.trim(),
        type,
        brand: brand.trim() || undefined,
        model: model.trim() || undefined,
        serialNumber: serialNumber.trim() || undefined,
        location: location.trim() || undefined,
        status,
        purchaseDate: purchaseDate || undefined,
      });

      resetForm();
    } catch {
      // Parent component displays API errors.
    } finally {
      setSubmitting(false);
    }
  }

  function resetForm() {
    setName("");
    setAssetTag("");
    setType("Laptop");
    setBrand("");
    setModel("");
    setSerialNumber("");
    setLocation("");
    setStatus("Active");
    setPurchaseDate("");
  }

  return (
    <form onSubmit={handleSubmit}>
      <div>
        <label htmlFor="assetTag">Asset Tag</label>
        <input
          id="assetTag"
          value={assetTag}
          onChange={(event) => setAssetTag(event.target.value)}
          required
          maxLength={50}
        />
      </div>

      <div>
        <label htmlFor="name">Name</label>
        <input
          id="name"
          value={name}
          onChange={(event) => setName(event.target.value)}
          required
          maxLength={100}
        />
      </div>

      <div>
        <label htmlFor="type">Type</label>
        <select
          id="type"
          value={type}
          onChange={(event) => setType(event.target.value as AssetType)}>
          {ASSET_TYPES.map((assetType) => (
            <option key={assetType} value={assetType}>
              {assetType}
            </option>
          ))}
        </select>
      </div>
      <div>
        <label htmlFor="status">Status</label>
        <select
          id="status"
          value={status}
          onChange={(event) => setStatus(event.target.value as AssetStatus)}>
          {ASSET_STATUSES.map((assetStatus) => (
            <option key={assetStatus} value={assetStatus}>
              {assetStatus}
            </option>
          ))}
        </select>
      </div>
      <div>
        <label htmlFor="brand">Brand</label>
        <input
          id="brand"
          value={brand}
          onChange={(event) => setBrand(event.target.value)}
          maxLength={100}
        />
      </div>

      <div>
        <label htmlFor="model">Model</label>
        <input
          id="model"
          value={model}
          onChange={(event) => setModel(event.target.value)}
          maxLength={100}
        />
      </div>

      <div>
        <label htmlFor="serialNumber">Serial number</label>
        <input
          id="serialNumber"
          value={serialNumber}
          onChange={(event) => setSerialNumber(event.target.value)}
          maxLength={100}
        />
      </div>

      <div>
        <label htmlFor="location">Location</label>
        <input
          id="location"
          value={location}
          onChange={(event) => setLocation(event.target.value)}
          maxLength={100}
        />
      </div>

      <div>
        <label htmlFor="purchaseDate">Purchase date</label>
        <input
          id="purchaseDate"
          type="date"
          value={purchaseDate}
          onChange={(event) => setPurchaseDate(event.target.value)}
        />
      </div>
      {error && <p role="alert">{error}</p>}
      <button type="submit" disabled={submitting}>
        {submitting ? "Creating..." : "Create asset"}
      </button>
    </form>
  );
}

export default AssetForm;
