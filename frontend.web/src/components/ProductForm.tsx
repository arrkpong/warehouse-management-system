import { useState } from "react";
import type { SubmitEvent } from "react";
import type { Product, ProductInput } from "../types";

type ProductFormProps = {
  product: Product | null;
  disabled: boolean;
  onSubmit: (product: ProductInput) => Promise<boolean>;
  onCancel: () => void;
};

export function ProductForm({
  product,
  disabled,
  onSubmit,
  onCancel,
}: ProductFormProps) {
  // Use the product values in edit mode and blank/default values in create mode.
  const [sku, setSku] = useState(product?.sku ?? "");
  const [name, setName] = useState(product?.name ?? "");
  const [unit, setUnit] = useState(product?.unit ?? "PCS");

  async function handleSubmit(event: SubmitEvent<HTMLFormElement>) {
    event.preventDefault();

    const saved = await onSubmit({ sku, name, unit });
    if (!saved) return;

    // Keep the entered values after an API error so the user can correct and
    // resubmit. Clear the form only after a successful create.
    if (!product) {
      setSku("");
      setName("");
      setUnit("PCS");
    }
  }

  return (
    <section>
      <h2>{product ? "Edit Product" : "Add Product"}</h2>
      <form onSubmit={handleSubmit}>
        <fieldset disabled={disabled}>
          <label>
            SKU
            <input
              value={sku}
              onChange={(event) => setSku(event.target.value)}
              placeholder="e.g. P001"
              maxLength={50}
              required
            />
          </label>

          <label>
            Product Name
            <input
              value={name}
              onChange={(event) => setName(event.target.value)}
              placeholder="e.g. Keyboard"
              maxLength={200}
              required
            />
          </label>

          <label>
            Unit
            <select
              value={unit}
              onChange={(event) => setUnit(event.target.value)}
              required
            >
              <option value="PCS">PCS (piece)</option>
              <option value="BOX">BOX (box)</option>
              <option value="PACK">PACK (pack)</option>
            </select>
          </label>

          <button type="submit">
            {product ? "Save Changes" : "Add Product"}
          </button>
          {product && (
            <button type="button" onClick={onCancel}>
              Cancel
            </button>
          )}
        </fieldset>
      </form>
    </section>
  );
}
