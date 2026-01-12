using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace StockExchange.Shared;

[JsonSerializable]
public class Stock
{

    public string Symbol { get; set; }

    public double Price { get; set; }

    public double Change { get; set; }

}