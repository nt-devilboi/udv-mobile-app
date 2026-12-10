namespace RandomCoffee.App.Services;

public class NoUrfuNetworkException(Exception? inner = null)
    : Exception("Подключитесь к сети УрФУ", inner);
