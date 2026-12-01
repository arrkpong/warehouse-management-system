import type { StockTransaction } from "../types";

type TransactionHistoryProps = {
  transactions: StockTransaction[];
};

function formatDate(value: string) {
  // Display the UTC timestamp using the user's local date and time settings.
  return new Date(value).toLocaleString();
}

// The API already sorts movements newest-first; this component presents them
// without changing the stored transaction data.
export function TransactionHistory({ transactions }: TransactionHistoryProps) {
  return (
    <section>
      <h2>Transaction History</h2>
      <div className="table-wrapper">
        <table>
          <thead>
            <tr>
              <th>Date</th>
              <th>SKU</th>
              <th>Product</th>
              <th>Type</th>
              <th>Quantity</th>
              <th>Note</th>
            </tr>
          </thead>
          <tbody>
            {transactions.map((transaction) => (
              <tr key={transaction.id}>
                <td>{formatDate(transaction.createdAtUtc)}</td>
                <td>{transaction.sku}</td>
                <td>{transaction.productName}</td>
                <td
                  className={
                    transaction.type === "In" ? "stock-in" : "stock-out"
                  }
                >
                  {transaction.type}
                </td>
                <td>{transaction.quantity}</td>
                <td>{transaction.note || "-"}</td>
              </tr>
            ))}
            {transactions.length === 0 && (
              <tr>
                <td colSpan={6}>No transactions found.</td>
              </tr>
            )}
          </tbody>
        </table>
      </div>
    </section>
  );
}
