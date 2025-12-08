namespace SisAzul.Domain.Entities;

public class ServiceOrderStatus: Entity
{
    /*
     * 
     * Possíveis status de uma ordem de serviço:
     * Aberta - Quando a ordem de serviço é criada e ainda não foi iniciada.
     * Agendada - Quando a ordem de serviço foi agendada para uma data futura.
     * Em andamento - Quando a ordem de serviço está sendo executada.
     * Concluída - Quando a ordem de serviço foi finalizada com sucesso.
     * Finalizada - Quando a ordem de serviço foi encerrada e todos os processos relacionados foram concluídos.
     * Cancelada - Quando a ordem de serviço foi cancelada antes de sua conclusão.
     * 
     */

    public string Name { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}
