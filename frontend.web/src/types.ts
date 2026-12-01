// Product shape returned by GET /api/products.
export type Product = {
  id: number;
  sku: string;
  name: string;
  unit: string;
  quantity: number;
  createdBy: string | null;
  updatedBy: string | null;
  createdAtUtc: string;
  updatedAtUtc: string | null;
};

// Create/update forms do not send ID or quantity; stock endpoints own quantity.
export type ProductInput = Pick<Product, "sku" | "name" | "unit">;

export type StockMovementType = "in" | "out";

export type StockMovementInput = {
  productId: number;
  quantity: number;
  note: string;
};

// One recorded stock movement returned by GET /api/stock/transactions.
export type StockTransaction = {
  id: number;
  productId: number;
  sku: string;
  productName: string;
  type: "In" | "Out";
  quantity: number;
  note: string | null;
  createdAtUtc: string;
};

export type WarehouseData = {
  products: Product[];
  transactions: StockTransaction[];
};
