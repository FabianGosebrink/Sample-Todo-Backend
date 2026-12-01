using Mapster;
using TodoBackend.Models;

namespace TodoBackend.MappingProfiles
{
    public class TodoMappings : IRegister
    {
        public void Register(TypeAdapterConfig config)
        {
            config.NewConfig<TodoEntity, TodoDto>().TwoWays();
            config.NewConfig<TodoCreateDto, TodoEntity>();
            config.NewConfig<TodoUpdateDto, TodoEntity>();
        }
    }
}
