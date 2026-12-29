using System;
using System.Collections.Generic;
using Microsoft.Extensions.DependencyInjection;
using ModelContextProtocol.Protocol;

namespace WinLegMCP.Tools
{
    public static class ErrorFilter
    {
        public static IMcpServerBuilder AddErrorFilter(this IMcpServerBuilder bld)
        {
            return bld.WithRequestFilters(filters =>
                filters.AddCallToolFilter(next => async (request, token) =>
                {
                    try
                    {
                        return await next(request, token);
                    }
                    catch (OperationCanceledException)
                    {
                        throw;
                    }
                    catch (Exception ex)
                    {
                        return new CallToolResult
                        {
                            IsError = true, Content = new List<ContentBlock>
                            {
                                new TextContentBlock { Text = ex.Message }
                            }
                        };
                    }
                }));
        }
    }
}