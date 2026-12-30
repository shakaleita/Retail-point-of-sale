using DS9.Domain;
int passed=0;
void Check(bool ok){if(!ok)throw new Exception("Assertion failed");passed++;}
void Reject(Action a){try{a();}catch(ArgumentException){passed++;return;}catch(InvalidOperationException){passed++;return;}throw new Exception("Expected rejection");}
var t=new Till();t.Add(new Item("A",3.25m,5));t.Add(new Item("B",1.50m,2));Reject(()=>t.Checkout("bad",[new("A",2),new("B",3)]));Check(t.Stock("A")==5);var r=t.Checkout("R1",[new("A",1),new("a",1),new("B",1)]);Check(r.Total==8m);Check(t.Checkout("R1",[new("B",1),new("A",2)])==r);Check(t.Stock("A")==3&&t.Stock("B")==1);Reject(()=>t.Checkout("R1",[new("A",1)]));
Console.WriteLine($"PASS: {passed} domain assertions");
