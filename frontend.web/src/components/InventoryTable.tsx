import type { Product } from "../types";

type InventoryTableProps = {
  products: Product[];
  onEdit: (product: Product) => void;
  onDelete: (id: number) => void;
};

// This component only renders products. App owns the data and handles the
// edit/delete actions passed in through callbacks.
export function InventoryTable({
  products,
  onEdit,
  onDelete,
}: InventoryTableProps) {
  return (
    <section>
      <h2>Inventory</h2>
      <div className="table-wrapper">
        <table>
          <thead>
            <tr>
              <th>SKU</th>
              <th>Product Name</th>
              <th>Unit</th>
              <th>Quantity</th>
              <th>Actions</th>
            </tr>
          </thead>
          <tbody>
            {products.map((product) => (
              <tr key={product.id}>
                <td>{product.sku}</td>
                <td>{product.name}</td>
                <td>{product.unit}</td>
                <td>{product.quantity}</td>
                <td>
                  <button type="button" onClick={() => onEdit(product)}>
                    Edit
                  </button>
                  <button type="button" onClick={() => onDelete(product.id)}>
                    Delete
                  </button>
                </td>
              </tr>
            ))}
            {products.length === 0 && (
              <tr>
                <td colSpan={5}>No products found.</td>
              </tr>
            )}
          </tbody>
        </table>
      </div>
    </section>
  );
}
