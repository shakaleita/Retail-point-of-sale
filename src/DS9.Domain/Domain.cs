namespace DS9.Domain;

public sealed record Item(string Sku,decimal Price,int Stock);
public sealed record Line(string Sku,int Quantity);
public sealed record Receipt(string Reference,decimal Total);
public sealed class Till {
 private readonly object gate=new();
 private readonly Dictionary<string,Item> inventory=new(StringComparer.OrdinalIgnoreCase);
 private readonly Dictionary<string,(string Fingerprint,Receipt Receipt)> receipts=new(StringComparer.Ordinal);
 public void Add(Item item){ArgumentException.ThrowIfNullOrWhiteSpace(item.Sku);if(item.Price<0||decimal.Round(item.Price,2)!=item.Price||item.Stock<0)throw new ArgumentException("Invalid item");lock(gate)inventory.Add(item.Sku.Trim(),item);}
 public int Stock(string sku){lock(gate)return inventory[sku].Stock;}
 public Receipt Checkout(string reference,IEnumerable<Line> lines){
  ArgumentException.ThrowIfNullOrWhiteSpace(reference);reference=reference.Trim();var items=lines.ToArray();
  if(items.Length==0||items.Any(l=>l.Quantity<=0||string.IsNullOrWhiteSpace(l.Sku)))throw new ArgumentException("Invalid lines");
  var order=items.GroupBy(l=>l.Sku.Trim().ToUpperInvariant()).OrderBy(g=>g.Key,StringComparer.Ordinal).Select(g=>new Line(g.Key,g.Sum(l=>l.Quantity))).ToArray();
  string fingerprint=System.Text.Json.JsonSerializer.Serialize(order);
  lock(gate){
   if(receipts.TryGetValue(reference,out var existing)){if(existing.Fingerprint!=fingerprint)throw new InvalidOperationException("Reference conflict");return existing.Receipt;}
   decimal total=0;
   foreach(var l in order){if(!inventory.TryGetValue(l.Sku,out var i)||i.Stock<l.Quantity)throw new InvalidOperationException("Insufficient stock");total=checked(total+i.Price*l.Quantity);}
   foreach(var l in order)inventory[l.Sku]=inventory[l.Sku] with{Stock=inventory[l.Sku].Stock-l.Quantity};
   var r=new Receipt(reference,total);receipts.Add(reference,(fingerprint,r));return r;
  }
 }
}
