<?php

namespace App\Infrastructure\Repositories;

use App\Domain\User\User as DomainUser;
use App\Domain\User\UserRepositoryInterface;
use App\Models\User as EloquentUser;

class EloquentUserRepository implements UserRepositoryInterface
{
    public function save(DomainUser $user): DomainUser
    {
        $eloquentUser = EloquentUser::create([
            'name'     => $user->name,
            'email'    => $user->email,
            'password' => $user->password,
        ]);

        return new DomainUser(
            id:       $eloquentUser->id,
            name:     $eloquentUser->name,
            email:    $eloquentUser->email,
            password: $eloquentUser->password,
        );
    }

    public function findByEmail(string $email): ?DomainUser
    {
        $eloquentUser = EloquentUser::where('email', $email)->first();

        if (!$eloquentUser) {
            return null;
        }

        return new DomainUser(
            id:       $eloquentUser->id,
            name:     $eloquentUser->name,
            email:    $eloquentUser->email,
            password: $eloquentUser->password,
        );
    }
}