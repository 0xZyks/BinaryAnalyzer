using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace Kitchensink.StateMachines
{
    // Génère des state machines (nested types compiler-generated, IAsyncStateMachine, etc.)
    public static class Iterators
    {
        public static IEnumerable<int> Range(int start, int count)
        {
            for (int i = 0; i < count; i++)
                yield return start + i;
        }

        public static IEnumerable<string> WithFinally()
        {
            try { yield return "a"; yield return "b"; }
            finally { Console.Write(""); }
        }

        public static IEnumerator<char> Enumerator() { yield return 'x'; yield break; }

        public static IEnumerable<T> Generic<T>(T[] arr) { foreach (var x in arr) yield return x; }
    }

    public class AsyncWork
    {
        public async Task<int> ComputeAsync(int x)
        {
            await Task.Delay(1);
            return x * 2;
        }

        public async Task SequenceAsync()
        {
            int a = await ComputeAsync(1);
            try { await Task.Yield(); }
            catch (Exception) { await Task.CompletedTask; }   // await dans catch
            finally { await Task.CompletedTask; }              // await dans finally
        }

        public async ValueTask<string> ValueTaskAsync() { await Task.Yield(); return "vt"; }

        public async void FireAndForget() { await Task.Yield(); }   // AsyncVoidMethodBuilder

        public static async IAsyncEnumerable<int> StreamAsync([EnumeratorCancellation] CancellationToken ct = default)
        {
            for (int i = 0; i < 3; i++)
            {
                await Task.Yield();
                yield return i;
            }
        }

        public static async Task<int> ConsumeStreamAsync()
        {
            int sum = 0;
            await foreach (var i in StreamAsync()) sum += i;
            await using var d = new AsyncDisposable();
            return sum;
        }

        public static async Task<T> GenericAsync<T>(Func<Task<T>> f) => await f().ConfigureAwait(false);
    }

    public sealed class AsyncDisposable : IAsyncDisposable
    {
        public ValueTask DisposeAsync() => ValueTask.CompletedTask;
    }
}
