import { useState } from "react";
import type { CreateAsset } from "../types/Asset";

interface AssetFormProps {
  onSubmit: (asset: CreateAsset) => Promise<void>;
}

function AssetForm({ onSubmit }: AssetFormProps) {
  const [name, setName] = useState("");
  const [assetTag, setAssetTag] = useState("");
  const [type, setType] = useState("Laptop");
  const [submitting, setSubmitting] = useState(false);

  async function handleSubmit(event: React.FormEvent) {
    event.preventDefault();

    try {
      setSubmitting(true);

      await onSubmit({
        name,
        assetTag,
        type,
        status: "Active",
      });

      setName("");
      setAssetTag("");
      setType("Laptop");
    } finally {
      setSubmitting(false);
    }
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
        />
      </div>

      <div>
        <label htmlFor="name">Name</label>
        <input
          id="name"
          value={name}
          onChange={(event) => setName(event.target.value)}
          required
        />
      </div>

      <div>
        <label htmlFor="type">Type</label>
        <select
          id="type"
          value={type}
          onChange={(event) => setType(event.target.value)}>
          <option value="Laptop">Laptop</option>
          <option value="Desktop">Desktop</option>
          <option value="Printer">Printer</option>
          <option value="PosTerminal">POS Terminal</option>
          <option value="NetworkDevice">Network Device</option>
          <option value="Other">Other</option>
        </select>
      </div>

      <button type="submit" disabled={submitting}>
        {submitting ? "Creating..." : "Create asset"}
      </button>
    </form>
  );
}

export default AssetForm;
