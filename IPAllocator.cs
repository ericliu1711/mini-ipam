// IPAllocator.cs

using System;
using System.Collections.Generic;

// Synchronous IP allocator
// List<string> for IP addresses

public class IPAllocator
{

    // 1. PRIVATE FIELDS
    private List<string> _allocatedIPs;
    private List<string> _availableIPs;


    // 2. CONSTRUCTOR

    // Creates the pool of IP addresses that the allocator is allowed to distribute
    public IPAllocator(string subnetPrefix, int poolSize)
    {
        if (!IsValidPrefix(subnetPrefix))
        {
            throw new ArgumentException("Subnet prefix must be 3 octets (0-255));
        }

        if (poolSize <= 0 || poolSize > 254)
        {
            throw new ArgumentOutOfRangeException("Pool size must be between 1 and 254.");
        }

        // initialize _allocatedIPs and _availableIPs
        // use a for loop to fill into _availableIPs
    }

    // 3. PROPERTIES
    public int TotalAvailable => _availableIPs.Count;

    public int TotalAllocated => _allocatedIPs.Count;


    // 4. PUBLIC METHODS
    public string? Allocate()
    {
        if (_availableIPs.Count == 0)
        {
            return null;
        }

        string ip = _availableIPs[0];
        _availableIPs.RemoveAt(0);
        _allocatedIPs.Add(ip);

        return ip;
    }

    public bool Release(string ip)
    {
        if (string.IsNullOrWhiteSpace(ip))
        {
            return false;
        }

        if (!_allocatedIPs.Remove(ip))
        {
            return false;
        }

        _availableIPs.Add(ip);
        return true;
    }

    // 5. PRIVATE METHODS
    private static bool IsValidPrefix(string prefix)
    {
        if (string.IsNullOrWhiteSpace(prefix))
        {
            return false;
        }

        string[] octets = prefix.Split('.');
        if (octets.Length != 3)
        {
            return false;
        }

        foreach (string octet in octets)
        {
            if (!int.TryParse(octet, out int number))
            {
                return false;
            }

            if (number < 0 || number > 255)
            {
                return false;
            }
        }

        return true;
    }

}
