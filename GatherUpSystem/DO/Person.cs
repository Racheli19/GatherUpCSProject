using GatherUp.core.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GatherUp.core.DO
{
    public class Person: IEntity
    {
        public required int Id { get; set; }
        public required string Name { get; init; }
        public required string Email { get; init; }

    }
}
