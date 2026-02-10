using Composite;

Console.WriteLine("LightHTML Composite Pattern");

// Create a list structure
// <ul>
//   <li class="item">Item 1</li>
//   <li class="item">Item 2</li>
//   <li class="item">Item 3</li>
// </ul>

var ul = new LightElementNode("ul", "block", "paired", []);

var li1 = new LightElementNode("li", "block", "paired", ["item"]);
li1.AddChild(new LightTextNode("Item 1"));

var li2 = new LightElementNode("li", "block", "paired", ["item"]);
li2.AddChild(new LightTextNode("Item 2"));

var li3 = new LightElementNode("li", "block", "paired", ["item"]);
li3.AddChild(new LightTextNode("Item 3"));

ul.AddChild(li1);
ul.AddChild(li2);
ul.AddChild(li3);

Console.WriteLine("Generated HTML:");
Console.WriteLine(ul.OuterHTML);

Console.WriteLine("\nComplex Structure (Table)");

// <table>
//   <tr>
//     <td>Row 1 Col 1</td>
//     <td>Row 1 Col 2</td>
//   </tr>
// </table>

var table = new LightElementNode("table", "block", "paired", ["table-striped"]);
var tr = new LightElementNode("tr", "block", "paired", []);
var td1 = new LightElementNode("td", "block", "paired", []);
td1.AddChild(new LightTextNode("Row 1 Col 1"));
var td2 = new LightElementNode("td", "block", "paired", []);
td2.AddChild(new LightTextNode("Row 1 Col 2"));

tr.AddChild(td1);
tr.AddChild(td2);
table.AddChild(tr);

Console.WriteLine(table.OuterHTML);