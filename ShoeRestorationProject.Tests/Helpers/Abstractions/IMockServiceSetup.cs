namespace ShoeRestorationProject.Tests.Helpers.Abstractions;

public interface IMockServiceSetup<TResponse>
{
    public void SetupGetAllAsync(IList<TResponse> response);

    public void SetupGetAllAsyncThrowsException();

    public void SetupGetByIdAsync(TResponse response);

    public void SetupGetByIdAsyncThrowsNotFoundException();

    public void SetupAddAsync(TResponse response);

    public void SetupAddAsyncThrowsUniqueObjectException();
    public void SetupAddAsyncThrowsBadRequestException();

    public void SetupDeleteAsync(TResponse response);

    public void SetupDeleteAsyncThrowsNotFoundException();

    public void SetupUpdateAsync(TResponse response);

    public void SetupUpdateAsyncThrowsNotFoundException();

    public void SetupUpdateAsyncThrowsUniqueObjectException();
}