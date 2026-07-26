import type { Asset } from "../types/Asset";

interface AssetTableProps {
  assets: Asset[];
}

function AssetTable({ assets }: AssetTableProps) {
  if (assets.length === 0) {
    return <p>No assets found.</p>;
  }

  return (
    <table>
      <thead>
        <tr>
          <th>Asset Tag</th>
          <th>Name</th>
          <th>Type</th>
          <th>Brand</th>
          <th>Model</th>
          <th>Location</th>
          <th>Status</th>
        </tr>
      </thead>

      <tbody>
        {assets.map((asset) => (
          <tr key={asset.id}>
            <td>{asset.assetTag}</td>
            <td>{asset.name}</td>
            <td>{asset.type}</td>
            <td>{asset.brand ?? "-"}</td>
            <td>{asset.model ?? "-"}</td>
            <td>{asset.location ?? "-"}</td>
            <td>{asset.status}</td>
          </tr>
        ))}
      </tbody>
    </table>
  );
}

export default AssetTable;
