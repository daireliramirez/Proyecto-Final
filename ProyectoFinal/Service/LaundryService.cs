using LaundryApp.Models;
using LaundryApp.Repository;

namespace LaundryApp.Services;

public class LaundryService(LaundryRepository laundryRepository) {


    private readonly LaundryRepository _laundryRepository = laundryRepository;

    public List<Laundry> FindAll()
    {
        return _laundryRepository.FindAll();
    }

    public bool ExistOne()
    {
        return _laundryRepository.ExistOne();
    }

    public int Delete(int id)
    {
        return _laundryRepository.Delete(id);
    }

    public int Create(string nombre, string horario, string direccion)
    {
        return _laundryRepository.Create(nombre, horario, direccion);
    }

    public int Update(int id, string nombre, string horario, string direccion)
    {
        return _laundryRepository.Update(id, nombre, horario, direccion);
    }
}