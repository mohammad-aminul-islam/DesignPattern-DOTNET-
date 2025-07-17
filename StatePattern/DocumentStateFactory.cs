using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StateDesignPattern;

public class DocumentStateFactory
{
    private readonly IEnumerable<IStateDocument> _stateDocuments;

    public DocumentStateFactory(IEnumerable<IStateDocument> stateDocuments)
    {
        _stateDocuments = stateDocuments;
    }

    public IStateDocument GetStateDocument(string stateName)
    {

    }
}
