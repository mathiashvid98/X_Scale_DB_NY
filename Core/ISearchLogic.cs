using System;
using System.Threading.Tasks;
using Core;

namespace Core;

public interface ISearchLogic
{
    Task<SearchResult> Search(String[] query, int maxAmount);
}